using System;
using BepInEx.Configuration;
using form;
using kairo.unity.form;
using UnityEngine;

namespace HSSQoL;

/// <summary>
/// Adds a 「回到标题」 button beside the main menu's 系统 tab, which the PC version no longer offers.
///
/// The game still has the flow: SubForm.CreateGoTitle() builds a TYPE_WEB (99) window in mode_ 3, and ProWeb's mode 3
/// calls FormManager.ChangeCurrentForm(AppData.frmTitle_), i.e. the title screen. ProMainMenu pushes the same window
/// when a dialog returns result 2 (result 1 = CreateAppliEnd, the quit dialog). Only the menu entry (text 333
/// 「タイトルへ」, next to 332 「ゲーム終了」) is gone from the 系统 list.
///
/// The main menu is SubForm type_ 2 (TYPE_MAIN_MENU). Its open tab is a separate SubForm in menuCurrent_ (type_ 30,
/// built by CreateMainSubMenu(type)) whose mode_ is the tab; DrawMainMenu draws it. (tab_ stays 0.) The button shows
/// while the top window is the main menu and menuCurrent_.mode_ == [GoTitle] SystemTab (configurable, so a wrong value
/// can be fixed without a rebuild).
/// Going to the title doesn't save: save first.
/// </summary>
internal static class GoTitle
{
    internal static ConfigEntry<bool> Enabled;
    internal static ConfigEntry<int> SystemTab;

    private const int MainMenu = 2;   // SubForm.TYPE_MAIN_MENU

    internal static void Bind(ConfigFile cfg)
    {
        Enabled = cfg.Bind("GoTitle", "Enabled", true,
            "Shows a 回到标题 (return to title screen) button beside the main menu's 系统 tab. Going to the title doesn't save: save first.");
        SystemTab = cfg.Bind("GoTitle", "SystemTab", 0,
            "mode_ of the main menu's open tab (menuCurrent_) when 系统 is open.");
    }

    private static bool _shown, _clicked;

    private static SubForm Top() => FormManagerBase.GetInstance()?.Top?.TryCast<SubForm>();

    /// <summary>Per frame from QoLBehaviour.Update (after a save is loaded).</summary>
    internal static void Tick()
    {
        if (!Enabled.Value) { _shown = false; return; }
        var top = Top();
        var tabForm = top != null && top.type_ == MainMenu ? top.menuCurrent_ : null;
        int tab = tabForm?.mode_ ?? -1;
        _shown = tab >= 0 && tab == SystemTab.Value;

        if (!_clicked) return;
        _clicked = false;
        if (!_shown) return;   // the tab closed between the click and this frame
        var window = SubForm.CreateGoTitle();
        bool ok = top.Push(window);
        Plugin.L.LogInfo($"[gotitle] pushed go-to-title window: {ok}");
    }

    private static GUIStyle _style;

    internal static void Draw()
    {
        if (!_shown) return;
        _style ??= new GUIStyle(GUI.skin.button) { fontSize = Math.Max(14, Screen.height / 40), fontStyle = FontStyle.Bold };
        // Right of the menu panel, over the map (the menu is modal, so the map ignores the click).
        var r = new Rect(Screen.width * 0.845f, Screen.height * 0.70f, Screen.width * 0.14f, Screen.height * 0.065f);
        if (GUI.Button(r, "回到标题", _style)) _clicked = true;
    }
}
