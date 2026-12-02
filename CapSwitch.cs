using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using data;
using game;
using HarmonyLib;
using kairo.unity.form;
using UnityEngine;

namespace HSSQoL;

/// <summary>
/// 满仓自动转职 (toggle with F5): when a power-up item (强化道具) reaches its inventory cap, run 转职满级 on a crew
/// in a combat party, so the food gets eaten instead of the next drops being thrown away.
///
/// Trigger: every inventory change goes through BaseDataExt.Add(num), which clamps the count at GetMaxNum() and
/// drops the rest (ISIL). Its callers (battle chests Player.ProReserveCasket, events, shops, prizes ...) call it
/// directly, so a postfix sees every gain. The postfix only sets a flag when a power-up item is now at its cap;
/// the work runs later from Update, once it's safe: no window or menu on top of the main view, no exploring
/// fight running, and no 连续转职 / game-window feed busy.
///
/// One run: walk the combat-party crews (Player.force_, party by party, slot by slot) starting after the last crew
/// used, and take the first eligible one:
///   - current job at max level,
///   - a job to switch to (JobSwitch.FindTarget: same rules as 转职满级, incl. AllowMedalJobs). With [PartyChain]
///     Mode = Balance: medal-free jobs first (any crew, in rotation); only if none, a medal job for the crews with the
///     fewest masteries in total, lowest first, within ToleranceRounds rounds of the lowest (see Candidates),
///   - enough usable food to bring the new job to max (estimated with the foods' average EXP), so a party crew
///     is never left at a low level.
/// Each switch (and a full item with no eligible crew) is listed in the F8 panel (KnowLog.AddEvent).
/// Then: job clear if not granted yet (silently, AutoFeed.JobClear), JobSwitch.Switch, AutoFeed.FeedDirect with
/// capped foods eaten first until they are Headroom below the cap. Rotation is kept in memory only.
/// If a food is still at its cap after a run, the next crew goes, at most once per party crew per trigger.
/// </summary>
internal static class CapSwitch
{
    internal static ConfigEntry<bool> Enabled, ShowIndicator;
    internal static ConfigEntry<KeyCode> ToggleKey;
    internal static ConfigEntry<int> Headroom;

    private static bool _dirty, _running;
    private static int _next;              // rotation cursor into the flattened party list
    private static int _runsLeft;          // runs allowed for the current trigger
    private static float _toastUntil, _waitUntil;

    private static void Log(string s) => Plugin.Dbg($"[capswitch] {s}");

    internal static void Bind(ConfigFile cfg)
    {
        Enabled = cfg.Bind("CapSwitch", "Enabled", false,
            "When a power-up item reaches its inventory cap, run 转职满级 on a combat-party crew (taking turns) so extra drops aren't wasted. Toggled with ToggleKey; remembered.");
        ToggleKey = cfg.Bind("CapSwitch", "ToggleKey", KeyCode.F5, "Toggles the auto job switch on capped power-up items.");
        Headroom = cfg.Bind("CapSwitch", "Headroom", 5,
            new ConfigDescription("While feeding, items at the cap are eaten first until they are this many below it (room for the next drops).",
                new AcceptableValueRange<int>(1, 999)));
        ShowIndicator = cfg.Bind("CapSwitch", "ShowIndicator", true, "Show a small label while the feature is on.");
    }

    internal static void Tick()
    {
        if (Input.GetKeyDown(ToggleKey.Value))
        {
            Enabled.Value = !Enabled.Value;
            _toastUntil = Time.unscaledTime + 2f;
            Log(Enabled.Value ? "on" : "off");
            if (Enabled.Value) Trigger("toggled on");   // items may already be at the cap
        }
        if (!Enabled.Value || !_dirty || !Plugin.LateReady) return;
        if (Time.unscaledTime < _waitUntil || !Safe()) return;
        try { RunOnce(); }
        catch (Exception e)
        {
            Plugin.L.LogError($"[capswitch] {e}");
            _dirty = false;
        }
        finally { _running = false; AutoFeed.DrainHeadroom = -1; }
    }

    private static void Trigger(string why)
    {
        if (!_dirty) Log($"trigger: {why}");
        _dirty = true;
        _runsLeft = -1;   // set from the party size on the first run
    }

    /// <summary>No window on top of the main view, no exploring fight, nothing else feeding.</summary>
    internal static bool Safe()
    {
        if (JobChain.Active || GameFeed.Busy) return false;
        var p = main.AppData.GetInstance()?.player_;
        if (p == null) return false;
        if (p.searchCourse_?.battle_ != null || p.surveyCourse_?.battle_ != null) return false;
        var fm = FormManagerBase.GetInstance();
        return fm?.Current != null && fm.Top != null && fm.Top.Pointer == fm.Current.Pointer;
    }

    private static List<AutoFeed.Food> Capped(List<AutoFeed.Food> foods) => foods.Where(f => f.MaxNum > 0 && f.Have >= f.MaxNum).ToList();

    internal static List<Character> PartyCrews(Player p)
    {
        var list = new List<Character>();
        var parties = p.force_;
        int n = parties?.Size() ?? 0;
        for (int pi = 0; pi < n; pi++)
        {
            var members = parties.Get(pi)?.TryCast<java.util.Vector>();
            int m = members?.Size() ?? 0;
            for (int si = 0; si < m; si++)
            {
                var c = members.Get(si)?.TryCast<Human>()?.crew_?.TryCast<Character>();
                if (c != null && !list.Any(x => x.Pointer == c.Pointer)) list.Add(c);
            }
        }
        return list;
    }

    private static void RunOnce()
    {
        _running = true;
        var app = main.AppData.GetInstance();
        var foods = AutoFeed.Foods(sample: true);
        var capped = Capped(foods);
        if (capped.Count == 0) { _dirty = false; return; }

        var crews = PartyCrews(app.player_);
        if (crews.Count == 0) { Done("没有战斗队伍成员", "no combat-party crew"); return; }
        if (_runsLeft < 0) _runsLeft = crews.Count;
        if (_runsLeft == 0) { Done(null, "every party crew had a turn this trigger; waiting for the next drop"); return; }

        string cappedNames = string.Join("、", capped.Select(f => $"{f.Name}{f.Have}/{f.MaxNum}"));
        foreach (var (idx, allowMedal) in Candidates(crews))
        {
            var c = crews[idx];
            var target = Eligible(c, app, foods, allowMedal, out string why);
            if (target == null) { Log($"skip {c.GetName()}{(allowMedal == true ? " (medal pass)" : "")}: {why}"); continue; }

            _next = idx + 1;
            _runsLeft--;
            string from = c.GetJob()?.name_ ?? $"#{c.jobID_}";
            Log($"capped: {cappedNames}; {c.GetName()} {from} -> {target.name_}");
            if (!c.IsMastedJob()) Log($"job clear first:{AutoFeed.JobClear(c)}");
            JobSwitch.Switch(c, target, app);
            AutoFeed.DrainHeadroom = Headroom.Value;
            AutoFeed.FeedDirect(c);
            AutoFeed.DrainHeadroom = -1;

            string lv = c.IsJobLvMax() ? "满级" : $"Lv{c.GetLv()}/{c.GetLvMax()}";
            string medal = target.medalNum_ > 0 ? $"，勋章 {target.medalNum_}" : "";
            Message($"{c.GetName()} {from}→{target.name_}（{lv}{medal}，累计 {c.jobMasterAllCount_}）");
            Log($"done: {AutoFeed.Describe(c)}");

            // Still capped: try the next crew after a short pause; otherwise this trigger is done.
            if (Capped(AutoFeed.Foods(sample: false)).Count == 0) _dirty = false;
            else _waitUntil = Time.unscaledTime + 0.5f;
            return;
        }
        Done($"{cappedNames} 已满，但没有可转职的队员", "no eligible party crew");
    }

    /// <summary>
    /// The crews to try, in order, as (index into crews, medal jobs allowed; null = AllowMedalJobs).
    /// MasterAll: every crew once, starting after the last one used, per AllowMedalJobs.
    /// Balance ([PartyChain] Mode): first the same rotation with medal-free jobs only; then, for a job that may cost
    /// medals, the crews with the fewest masteries in total (jobMasterAllCount_), lowest first, as long as they are
    /// at most ToleranceRounds rounds above the lowest crew (PartyChain.MedalLimit).
    /// </summary>
    private static IEnumerable<(int idx, bool? allowMedal)> Candidates(List<Character> crews)
    {
        bool balance = PartyChain.Mode.Value == PartyChain.RunMode.Balance;
        for (int k = 0; k < crews.Count; k++)
            yield return ((_next + k) % crews.Count, balance ? false : null);
        if (!balance) yield break;
        int limit = PartyChain.MedalLimit(crews.Min(c => c.jobMasterAllCount_));
        foreach (int i in Enumerable.Range(0, crews.Count).OrderBy(i => crews[i].jobMasterAllCount_))
        {
            if (crews[i].jobMasterAllCount_ > limit) yield break;
            yield return (i, true);
        }
    }

    /// <summary>The job to switch to, or null with the reason.</summary>
    private static Job Eligible(Character c, main.AppData app, List<AutoFeed.Food> foods, bool? allowMedal, out string why)
    {
        if (!c.IsJobLvMax()) { why = $"{c.GetJobName()} Lv {c.GetLv()}/{c.GetLvMax()}, not max"; return null; }
        var target = JobSwitch.FindTarget(c, app, allowMedal);
        if (target == null) { why = "no job to switch to"; return null; }
        if (!EnoughFood(c, target, foods, out why)) return null;
        return target;
    }

    /// <summary>
    /// Whether the usable food (estimated with the foods' average EXP, KeepAtLeast left alone) brings
    /// <paramref name="target"/> from Lv 1 to max, with 5% to spare. Foods must come from AutoFeed.Foods(sample: true).
    /// </summary>
    internal static bool EnoughFood(Character c, Job target, List<AutoFeed.Food> foods, out string why)
    {
        // EXP the new job needs from Lv 1: GetLvMax/GetLvExp read the current job, so look with it set briefly.
        int old = c.jobID_, need;
        c.jobID_ = target.id_;
        try { need = c.GetLvExp(c.GetLvMax()); }
        finally { c.jobID_ = old; }
        int keep = AutoFeed.KeepAtLeast.Value;
        double have = foods.Where(f => f.Avg > 0).Sum(f => Math.Max(0, f.Have - keep) * f.Avg);
        if (have < need * 1.05) { why = $"not enough food for {target.name_} (need {need:N0} EXP, have ~{have:N0})"; return false; }
        why = null;
        return true;
    }

    private static void Done(string msg, string log)
    {
        Log(log);
        if (msg != null) Message(msg);
        _dirty = false;
    }

    /// <summary>Goes to the F8 panel's 满仓自动转职 list.</summary>
    private static void Message(string s) => KnowLog.AddEvent(s);

    /// <summary>Any inventory gain: flag when a power-up item is now at its cap.</summary>
    [HarmonyPatch(typeof(BaseDataExt), nameof(BaseDataExt.Add))]
    internal static class AddPatch
    {
        private static void Postfix(BaseDataExt __instance, int num)
        {
            if (num <= 0 || _running || !Enabled.Value) return;
            try
            {
                var it = __instance?.TryCast<ItemData>();
                if (it == null || it.type_ != ItemData.TYPE_POWER_UP || !it.IsMaxNum()) return;
                Trigger($"{it.GetName()} +{num} -> {it.GetNum()}/{it.GetMaxNum()}");
            }
            catch (Exception e) { Plugin.L.LogError($"[capswitch] Add postfix: {e.Message}"); }
        }
    }

    internal static void Draw()
    {
        bool label = Time.unscaledTime < _toastUntil || (Enabled.Value && ShowIndicator.Value);
        if (!label) return;
        var style = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperRight };
        float y = 8;
        if (SpeedHack.Active && SpeedHack.ShowIndicator.Value) y += 22;
        if (DungeonSkip.LabelShown) y += 22;
        if (JobMasterSkip.LabelShown) y += 22;
        Shadowed(new Rect(Screen.width - 410, y, 400, 24), Enabled.Value ? "♻ 满仓自动转职" : "满仓自动转职 关", style);
    }

    private static void Shadowed(Rect r, string text, GUIStyle style)
    {
        GUI.color = new Color(0, 0, 0, 0.6f);
        GUI.Label(new Rect(r.x + 1, r.y + 1, r.width, r.height), text, style);
        GUI.color = Color.white;
        GUI.Label(r, text, style);
    }
}
