using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using data;
using game;

namespace HSSQoL;

/// <summary>
/// "队伍连续转职" button in the F8 panel: runs 连续转职 on every crew in a combat party (Player.force_, party by
/// party, slot by slot), one after another, without opening any page or window.
///
/// Per crew it repeats, like 连续转职 but on the direct path 满仓自动转职 uses:
///   1. current job below max level → AutoFeed.FeedDirect (强化满级); still below max → out of food, stop everything,
///   2. AutoFeed.JobClear, in case the job is at max but not mastered yet,
///   3. JobSwitch.FindTarget; none → this crew is done (knowledge / mastered count), except when an unmastered job
///      is refused only for medals (CheckJobChange == -3) with AllowMedalJobs on → not enough medals, stop everything,
///   4. CapSwitch.EnoughFood for the new job; not enough → stop everything (the crew stays on its maxed job),
///   5. JobSwitch.Switch, AutoFeed.FeedDirect; short of max → stop everything.
/// FeedDirect grants the job master itself when it reaches max, so jobs are counted from the game's mastered list
/// (Track): a change around any feed or job clear means the current job was mastered. A shrink means the game reset
/// the list after the last job of a round; that crew is then done.
/// The run happens in one Update, only with the main view on top (no game window open) and nothing feeding.
/// Parties out exploring, even mid-fight, are included: the whole run happens within one frame.
/// The result goes to the F8 panel's event list: a header line, one line per crew that mastered jobs (and the crew
/// the run stopped on), and one line counting the crews that mastered nothing.
/// </summary>
internal static class PartyChain
{
    private const int MedalShort = -3;   // Character.CheckJobChange: not enough medals

    private static bool _requested;
    internal static bool Pending => _requested;

    private static void Log(string s) => Plugin.Dbg($"[partychain] {s}");

    /// <summary>From the F8 panel button (OnGUI): the run itself happens in the next Update.</summary>
    internal static void Request() => _requested = true;

    internal static void Tick()
    {
        if (!_requested) return;
        _requested = false;
        if (JobChain.Active || GameFeed.Busy) { KnowLog.AddEvent("队伍连续转职：正在强化或连续转职，请稍后再试"); return; }
        var fm = kairo.unity.form.FormManagerBase.GetInstance();
        if (fm?.Current == null || fm.Top == null || fm.Top.Pointer != fm.Current.Pointer)
        {
            KnowLog.AddEvent("队伍连续转职：请先关闭游戏窗口");
            return;
        }
        Run();
    }

    private sealed class Result { public string Name; public readonly List<string> Mastered = new(); }

    private static void Run()
    {
        var sw = Stopwatch.StartNew();
        var app = main.AppData.GetInstance();
        var crews = CapSwitch.PartyCrews(app.player_);
        var results = new List<Result>();
        string abort = null;
        int jobs = app.jobList_?.Length ?? 0;
        Log($"start: {crews.Count} party crew(s)");

        foreach (var c in crews)
        {
            var r = new Result { Name = c.GetName() ?? "?" };
            results.Add(r);
            try { abort = RunCrew(c, app, jobs, r); }
            catch (Exception e)
            {
                Plugin.L.LogError($"[partychain] {r.Name}: {e}");
                abort = "出错";
            }
            Log($"{r.Name}: {r.Mastered.Count} mastered [{string.Join(", ", r.Mastered)}], {abort ?? "done"}; {AutoFeed.Describe(c)}");
            if (abort != null) break;
        }

        int total = 0;
        foreach (var r in results) total += r.Mastered.Count;
        Log($"done in {sw.ElapsedMilliseconds} ms: {total} mastered{(abort != null ? $", aborted: {abort}" : "")}");

        // The panel lists events newest first, so add bottom-up: the idle-crew count, crews that mastered jobs, header.
        // Crews that mastered nothing share one line so the list stays short.
        var lines = new List<string>();
        for (int i = 0; i < results.Count; i++)
        {
            var r = results[i];
            bool stoppedHere = abort != null && i == results.Count - 1;
            if (r.Mastered.Count > 0 || stoppedHere)
                lines.Add($"  {r.Name}：精通 {r.Mastered.Count} 个职业" + (stoppedHere ? $"（{abort}）" : ""));
        }
        int idle = results.Where((r, i) => r.Mastered.Count == 0 && !(abort != null && i == results.Count - 1)).Count();
        if (idle > 0) lines.Add($"  {(lines.Count > 0 ? "其余 " : "")}{idle} 人没有精通新职业");
        for (int i = lines.Count - 1; i >= 0; i--) KnowLog.AddEvent(lines[i]);

        if (crews.Count == 0) KnowLog.AddEvent("队伍连续转职：没有战斗队伍成员");
        else
            KnowLog.AddEvent(abort != null
                ? $"队伍连续转职中止（{abort}）：共精通 {total} 个职业"
                : $"队伍连续转职完成：{results.Count} 人，共精通 {total} 个职业");
    }

    /// <summary>Runs one crew. Returns null to go on with the next crew, or why the whole run stops.</summary>
    private static string RunCrew(Character c, main.AppData app, int jobs, Result r)
    {
        for (int step = 0; step < jobs * 2 + 4; step++)
        {
            // 1. Current job to max first (FeedDirect also grants the job master at max).
            if (!c.IsJobLvMax())
            {
                bool done = Track(c, r, () => AutoFeed.FeedDirect(c));
                if (!c.IsJobLvMax()) return "强化道具不足";
                if (done) return null;
            }

            // 2. Job clear (silently), in case the job is at max but not mastered yet.
            if (Track(c, r, () => AutoFeed.JobClear(c))) return null;

            // 3. Next job.
            var target = JobSwitch.FindTarget(c, app);
            if (target == null)
            {
                if (MedalBlocked(c, app)) return "勋章不足";
                return null;   // the normal end for a crew
            }

            // 4. Enough food to bring it to max?
            if (!CapSwitch.EnoughFood(c, target, AutoFeed.Foods(sample: true), out string why))
            {
                Log($"{r.Name}: {why}");
                return "强化道具不足";
            }

            // 5. Switch and feed (the feed grants the job master).
            JobSwitch.Switch(c, target, app);
            bool reset = Track(c, r, () => AutoFeed.FeedDirect(c));
            if (!c.IsJobLvMax()) return "强化道具不足";
            if (reset) return null;
        }
        Log($"{r.Name}: step cap reached");
        return null;
    }

    /// <summary>
    /// Runs <paramref name="act"/> and records the current job as mastered when the game's mastered list changed:
    /// it grew (the job was added), or shrank (it was the last one, and the game reset the list for a new round).
    /// Returns true on a reset: every job is mastered, so this crew is done (like 连续转职).
    /// </summary>
    private static bool Track(Character c, Result r, Action act)
    {
        string job = c.GetJob()?.name_ ?? $"#{c.jobID_}";
        int before = c.masterJob_?.Size() ?? 0;
        act();
        int after = c.masterJob_?.Size() ?? 0;
        if (after != before)
        {
            r.Mastered.Add(job);
            Log($"{r.Name}: mastered {job} (mastered list {before} -> {after})");
        }
        return after < before;
    }

    /// <summary>With medal jobs allowed: an unmastered job the game refuses only for lack of medals.</summary>
    private static bool MedalBlocked(Character c, main.AppData app)
    {
        if (!JobSwitch.AllowMedalJobs.Value) return false;
        foreach (var job in app.jobList_)
        {
            if (job == null || job.id_ == c.jobID_ || c.CheckJobMaster(job)) continue;
            if (job.medalNum_ > 0 && c.CheckJobChange(job) == MedalShort)
            {
                Log($"{c.GetName()}: {job.name_} needs {job.medalNum_} medal(s)");
                return true;
            }
        }
        return false;
    }
}
