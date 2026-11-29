using System;
using BepInEx.Configuration;
using data;
using game;
using HarmonyLib;

namespace HSSQoL;

/// <summary>
/// 修复「节约心」: fixes a bug in the game itself. Skill #41 節約の心 (怪盗's job skill, Skill.TYPE_BILKING = 24,
/// value_ = 60) says "high chance to save on ship facility fees", but in the shipped game it does nothing.
///
/// Human.VisitAction (x86 at 0x1046F730) is where a crew pays for a facility visit. It calls
/// crew_.GetSetSkill(24) and, if the crew has the skill set, Lib.Random(101), but then discards the roll: it goes
/// straight on to ShipInChipModel.GetUseCost() and charges the full fee (costType_ 0 = research points via
/// AddResearchPoint, 1 = gold via AddMoney; can't afford = visit cancelled). The "make it free" branch is missing.
///
/// Fix: VisitAction runs every frame while a crew uses a facility, as a little state machine on scr[1]; state 0
/// is the payment step (then it sets scr[1] = 1). So we roll once, in our prefix, only when scr[1] == 0 and the
/// crew has the skill set (crew_.GetSetSkill(24) != null). While that call runs, every GetUseCost returns 0 if the
/// roll was below the skill's value_ (60 → about 60%). Other code also asks GetUseCost inside VisitAction (our own
/// MoneyLog prefix does, every frame, to label the fee), so the roll can't live in the GetUseCost hook: it would
/// roll every frame and be used up before the game's real charge. Our prefix runs first (Priority.First) so
/// MoneyLog already sees the discounted fee. GetUseCost outside VisitAction (SubForm.DrawBuildInfo, the price
/// display) is untouched.
/// </summary>
[HarmonyPatch]
internal static class ThriftFix
{
    internal static ConfigEntry<bool> Enabled;

    private const int TypeBilking = 24; // Skill.TYPE_BILKING

    private static bool _active, _free;
    private static readonly Random Rng = new();

    internal static void Bind(ConfigFile cfg)
    {
        Enabled = cfg.Bind("ThriftFix", "Enabled", true,
            "Fixes a bug in the game: the 節約の心 skill (怪盗's job skill, \"high chance to save on ship facility fees\") " +
            "does nothing in the original game, because the game rolls the chance and then ignores the result. " +
            "With this on, a crew with the skill set gets a free facility visit with the skill's own chance (60%). " +
            "Set to false for the original (bugged) behaviour. Edit, then restart the game.");
    }

    [HarmonyPatch(typeof(Human), nameof(Human.VisitAction))]
    [HarmonyPrefix]
    [HarmonyPriority(Priority.First)]
    private static void VisitPre(Human __instance, Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppStructArray<int> scr)
    {
        _active = false;
        if (!Enabled.Value || scr == null || scr.Length < 2 || scr[1] != 0) return; // not the payment step
        try
        {
            var skill = __instance?.crew_?.GetSetSkill(TypeBilking);
            if (skill == null) return;
            // 0..100, same range as the game's own (discarded) Lib.Random(101)
            _free = Rng.Next(101) < skill.value_;
            _active = true;
        }
        catch (Exception e) { Plugin.L.LogError($"[thrift] {e.Message}"); }
    }

    [HarmonyPatch(typeof(Human), nameof(Human.VisitAction))]
    [HarmonyFinalizer]
    private static void VisitFin() => _active = false;

    [HarmonyPatch(typeof(ShipInChipModel), nameof(ShipInChipModel.GetUseCost))]
    [HarmonyPostfix]
    private static void CostPost(ref int __result)
    {
        if (_active && _free) __result = 0;
    }
}
