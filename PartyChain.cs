using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using BepInEx.Configuration;
using data;
using game;

namespace HSSQoL;

/// <summary>
/// "队伍连续转职" button in the F8 panel: runs 连续转职 on the crews in combat parties (Player.force_, party by party,
/// slot by slot), without opening any page or window. The whole run happens within one Update, only with the main
/// view on top (no game window open) and nothing feeding; parties out exploring, even mid-fight, are included.
///
/// One step (Step), on the direct path 满仓自动转职 uses:
///   1. current job below max level → AutoFeed.FeedDirect (强化满级); still below max → out of food, stop everything,
///   2. AutoFeed.JobClear, in case the job is at max but not mastered yet,
///   3. JobSwitch.FindTarget (medal jobs allowed or not, per mode); none → this crew is done, except when a medal job
///      is blocked only by medals (MedalBlocked) while medal jobs are allowed → not enough medals, stop everything,
///   4. CapSwitch.EnoughFood for the new job; not enough → stop everything (the crew stays on its maxed job),
///   5. JobSwitch.Switch, AutoFeed.FeedDirect (which grants the job master at max); short of max → stop everything.
/// A crew is also done when the game resets its mastered list (every job mastered this round), like 连续转职.
///
/// Mode MasterAll: every crew in turn, as many steps as it can (medal jobs per JobSwitch.AllowMedalJobs).
/// Mode Balance: medals, not knowledge, are the bottleneck, so they go to the crews that are behind:
///   1. every crew masters all the jobs it can that cost no medals,
///   2. then, repeatedly, the crew with the fewest masteries in total (Character.jobMasterAllCount_) takes one step
///      that may cost medals, then masters any medal-free jobs that step unlocked. A crew more than ToleranceRounds rounds (one
///      round = every job in the job list) ahead of the lowest one waits. Crews that can't take a step (knowledge) are passed over; the run ends when no crew
///      within reach of the lowest can move.
///
/// Masteries are counted from Character.jobMasterAllCount_: the game's own lifetime count, saved with the crew;
/// AddJobMasterBonus(job) adds 1 every time a job is mastered (ISIL), and nothing resets it.
/// The result goes to the F8 panel's event list: a header line, one line per crew that mastered jobs (and the crew
/// the run stopped on), and one line counting the crews that mastered nothing.
/// </summary>
internal static class PartyChain
{
    internal enum RunMode { MasterAll, Balance }

    internal static ConfigEntry<RunMode> Mode;
    internal static ConfigEntry<int> ToleranceRounds;

    private static bool _requested;
    internal static bool Pending => _requested;

    private static void Log(string s) => Plugin.Dbg($"[partychain] {s}");

    internal static void Bind(ConfigFile cfg)
    {
        Mode = cfg.Bind("PartyChain", "Mode", RunMode.MasterAll,
            "How the 队伍连续转职 button in the F8 panel and 满仓自动转职 (F5) pick jobs. MasterAll: every combat-party crew masters as many jobs as it can (medal jobs per [JobSwitch] AllowMedalJobs). " +
            "Balance: medal-free jobs first, for any crew; medal jobs only go to the crews with the fewest masteries in total, so the party evens out (spends medals, whatever AllowMedalJobs says).");
        ToleranceRounds = cfg.Bind("PartyChain", "ToleranceRounds", 1,
            new ConfigDescription("Balance mode (F8 button and 满仓自动转职): a crew may spend medals only while its total masteries are at most this many rounds above the lowest crew's (one round = mastering every job). 0 = only the lowest crews.",
                new AcceptableValueRange<int>(0, 20)));
    }

    /// <summary>
    /// Balance mode: the highest lifetime mastery count that may still spend medals, given the party's lowest.
    /// ToleranceRounds rounds of every job above the lowest crew.
    /// </summary>
    internal static int MedalLimit(int lowest)
    {
        int jobs = main.AppData.GetInstance()?.jobList_?.Length ?? 0;
        return lowest + ToleranceRounds.Value * jobs;
    }

    internal static string ButtonLabel => Mode.Value == RunMode.Balance ? "队伍均衡转职" : "队伍连续转职";

    /// <summary>From the F8 panel button (OnGUI): the run itself happens in the next Update.</summary>
    internal static void Request() => _requested = true;

    internal static void Tick()
    {
        if (!_requested) return;
        _requested = false;
        string title = ButtonLabel;
        if (JobChain.Active || GameFeed.Busy) { KnowLog.AddEvent($"{title}：正在强化或连续转职，请稍后再试"); return; }
        var fm = kairo.unity.form.FormManagerBase.GetInstance();
        if (fm?.Current == null || fm.Top == null || fm.Top.Pointer != fm.Current.Pointer)
        {
            KnowLog.AddEvent($"{title}：请先关闭游戏窗口");
            return;
        }
        Run(title);
    }

    private sealed class Result
    {
        public Character C;
        public string Name;
        public int Start;                 // jobMasterAllCount_ before the run
        public int Mastered => Total(C) - Start;
    }

    private static int Total(Character c) => c.jobMasterAllCount_;

    private enum Outcome { Moved, Done, Abort }

    private static void Run(string title)
    {
        var sw = Stopwatch.StartNew();
        var app = main.AppData.GetInstance();
        var results = CapSwitch.PartyCrews(app.player_)
            .Select(c => new Result { C = c, Name = c.GetName() ?? "?", Start = Total(c) }).ToList();
        int jobs = app.jobList_?.Length ?? 0;
        int cap = jobs * 2 + 4;
        bool balance = Mode.Value == RunMode.Balance;
        Log($"start ({Mode.Value}): {results.Count} party crew(s)");

        string abort = null;
        Result stoppedOn = null;
        try
        {
            // MasterAll: everything each crew can do. Balance phase 1: everything that costs no medals.
            foreach (var r in results)
            {
                abort = Chain(r, app, balance ? false : null, cap);
                if (abort != null) { stoppedOn = r; break; }
            }
            if (balance && abort == null) abort = Balance(results, app, cap, out stoppedOn);
        }
        catch (Exception e)
        {
            Plugin.L.LogError($"[partychain] {e}");
            abort = "出错";
        }
        foreach (var r in results) Log($"{r.Name}: +{r.Mastered} (total {Total(r.C)}); {AutoFeed.Describe(r.C)}");
        int total = results.Sum(r => r.Mastered);
        Log($"done in {sw.ElapsedMilliseconds} ms: {total} mastered{(abort != null ? $", aborted on {stoppedOn?.Name}: {abort}" : "")}");

        // The panel lists events newest first, so add bottom-up: the idle-crew count, crews that mastered jobs, header.
        var lines = new List<string>();
        foreach (var r in results)
            if (r.Mastered > 0 || r == stoppedOn)
                lines.Add($"  {r.Name}：精通 {r.Mastered} 个职业（累计 {Total(r.C)}）" + (r == stoppedOn ? $"（{abort}）" : ""));
        int idle = results.Count(r => r.Mastered == 0 && r != stoppedOn);
        if (idle > 0) lines.Add($"  {(lines.Count > 0 ? "其余 " : "")}{idle} 人没有精通新职业");
        for (int i = lines.Count - 1; i >= 0; i--) KnowLog.AddEvent(lines[i]);

        if (results.Count == 0) { KnowLog.AddEvent($"{title}：没有战斗队伍成员"); return; }
        string range = balance ? $"，累计 {results.Min(r => Total(r.C))}–{results.Max(r => Total(r.C))}" : "";
        KnowLog.AddEvent(abort != null
            ? $"{title}中止（{abort}）：共精通 {total} 个职业{range}"
            : $"{title}完成：{results.Count} 人，共精通 {total} 个职业{range}");
    }

    /// <summary>
    /// Balance phase 2: the crew with the fewest masteries in total takes one step that may cost medals, then masters
    /// whatever medal-free jobs that unlocked; repeat. Crews above MedalLimit (ToleranceRounds rounds over the lowest) wait.
    /// Returns why the whole run stops, or null.
    /// </summary>
    private static string Balance(List<Result> results, main.AppData app, int cap, out Result stoppedOn)
    {
        stoppedOn = null;
        for (int round = 0; round < results.Count * cap; round++)
        {
            int limit = MedalLimit(results.Min(r => Total(r.C)));
            Result moved = null;
            foreach (var r in results.OrderBy(r => Total(r.C)))
            {
                if (Total(r.C) > limit) break;   // everyone left is ahead: they wait
                int before = Total(r.C);
                var o = Step(r, app, true, out string abort);
                if (o == Outcome.Abort) { stoppedOn = r; return abort; }
                if (o == Outcome.Moved || Total(r.C) > before) { moved = r; break; }
                // Done without progress: this crew can't move right now (knowledge); try the next one.
            }
            if (moved == null) return null;
            string a = Chain(moved, app, false, cap);
            if (a != null) { stoppedOn = moved; return a; }
        }
        Log("balance: round cap reached");
        return null;
    }

    /// <summary>Steps one crew until it's done. Returns why the whole run stops, or null.</summary>
    private static string Chain(Result r, main.AppData app, bool? allowMedal, int cap)
    {
        for (int i = 0; i < cap; i++)
        {
            var o = Step(r, app, allowMedal, out string abort);
            if (o == Outcome.Abort) return abort;
            if (o == Outcome.Done) return null;
        }
        Log($"{r.Name}: step cap reached");
        return null;
    }

    /// <summary>One job: current job to max and mastered, then switch to the next one and bring it to max.</summary>
    private static Outcome Step(Result r, main.AppData app, bool? allowMedal, out string abort)
    {
        abort = null;
        var c = r.C;
        // 1. Current job to max first (FeedDirect also grants the job master at max).
        if (!c.IsJobLvMax())
        {
            bool reset = Track(r, () => AutoFeed.FeedDirect(c));
            if (!c.IsJobLvMax()) { abort = "强化道具不足"; return Outcome.Abort; }
            if (reset) return Outcome.Done;
        }

        // 2. Job clear (silently), in case the job is at max but not mastered yet.
        if (Track(r, () => AutoFeed.JobClear(c))) return Outcome.Done;

        // 3. Next job.
        bool medal = allowMedal ?? JobSwitch.AllowMedalJobs.Value;
        var target = JobSwitch.FindTarget(c, app, medal);
        if (target == null)
        {
            if (medal && MedalBlocked(c, app)) { abort = "勋章不足"; return Outcome.Abort; }
            return Outcome.Done;
        }

        // 4. Enough food to bring it to max?
        if (!CapSwitch.EnoughFood(c, target, AutoFeed.Foods(sample: true), out string why))
        {
            Log($"{r.Name}: {why}");
            abort = "强化道具不足";
            return Outcome.Abort;
        }

        // 5. Switch and feed (the feed grants the job master).
        if (target.medalNum_ > 0) Log($"{r.Name}: {target.name_} costs {target.medalNum_} medal(s), have {app.player_.GetResearchPoint(1)}");
        JobSwitch.Switch(c, target, app);
        bool done = Track(r, () => AutoFeed.FeedDirect(c));
        if (!c.IsJobLvMax()) { abort = "强化道具不足"; return Outcome.Abort; }
        return done ? Outcome.Done : Outcome.Moved;
    }

    /// <summary>
    /// Runs <paramref name="act"/> and logs a mastery (jobMasterAllCount_ went up). Returns true when the game reset
    /// the mastered list (it shrank: every job mastered this round), which ends this crew's chain like 连续转职.
    /// </summary>
    private static bool Track(Result r, Action act)
    {
        var c = r.C;
        string job = c.GetJob()?.name_ ?? $"#{c.jobID_}";
        int before = c.masterJob_?.Size() ?? 0, totalBefore = Total(c);
        act();
        int after = c.masterJob_?.Size() ?? 0;
        if (Total(c) != totalBefore) Log($"{r.Name}: mastered {job} (total {totalBefore} -> {Total(c)}, mastered list {before} -> {after})");
        return after < before;
    }

    /// <summary>
    /// An unmastered medal job the crew has the knowledge for but not the medals. (CheckJobChange returns -3 for
    /// medals before it looks at knowledge, so the knowledge requirement is checked here too.)
    /// </summary>
    private static bool MedalBlocked(Character c, main.AppData app)
    {
        const int MedalShort = -3;
        foreach (var job in app.jobList_)
        {
            if (job == null || job.medalNum_ <= 0 || job.id_ == c.jobID_ || c.CheckJobMaster(job)) continue;
            if (c.CheckJobChange(job) != MedalShort || !HasKnowledge(c, job)) continue;
            Log($"{c.GetName()}: {job.name_} needs {job.medalNum_} medal(s), have {app.player_.GetResearchPoint(1)}");
            return true;
        }
        return false;
    }

    private static bool HasKnowledge(Character c, Job job)
    {
        var req = job.jobChange_;
        if (req == null) return true;
        var lv = c.knowLv_;
        for (int i = 0; i < req.Length; i++)
        {
            var p = req[i];
            if (p == null || p.Length < 2) continue;
            if (p[0] >= 0 && p[0] < lv.Length && lv[p[0]] < p[1]) return false;
        }
        return true;
    }
}
