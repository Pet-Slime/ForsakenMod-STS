using System.Reflection;
using ForsakenMod.ForsakenModCode.Helpers;
using HarmonyLib;
using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// UI ATTACH (MAIN ENTRY POINT)
// =====================================================
[HarmonyPatch(typeof(NCombatUi), "Activate")]
public static class ForsakenUiAttachPatch
{
    private static readonly FieldInfo? StateField =
        typeof(NCombatUi).GetField("_state", BindingFlags.Instance | BindingFlags.NonPublic);

    [HarmonyPostfix]
    public static void Postfix(NCombatUi __instance)
    {

        // ----------------------------------
        // GET STATE
        // ----------------------------------
        var state = StateField?.GetValue(__instance) as CombatState;
        if (state == null)
            return;

        var player = LocalContext.GetMe(state);
        if (player == null)
            return;

        // ----------------------------------
        // CHARACTER CHECK
        // ----------------------------------
        if (player.Character.Id.ToString() != "Forsaken")
            return;
        // ----------------------------------
        // PREVENT DUPLICATES
        // ----------------------------------
        foreach (var child in __instance.GetChildren())
        {
            if (child is Control c && c.Name == "ForsakenResourceUI")
                return;
        }

        // ----------------------------------
        // CREATE UI
        // ----------------------------------
        var scene = GD.Load<PackedScene>(
            "res://ForsakenMod/scenes/creature_visuals/forsaken_resource_ui.tscn"
        );

        var ui = scene.Instantiate<Control>();
        ui.Name = "ForsakenResourceUI";

        __instance.AddChild(ui);

        // ----------------------------------
        // GHOUL UI
        // ----------------------------------
        var ghoulScene = GD.Load<PackedScene>(
            "res://ForsakenMod/scenes/creature_visuals/ghoul_ui.tscn"
        );

        var ghoulUI = ghoulScene.Instantiate<Control>();
        ghoulUI.Name = "GhoulUI";

        __instance.AddChild(ghoulUI);

        GD.Print("[GHOUL] GhoulUI attached");

        // ----------------------------------
        // INIT
        // ----------------------------------
        ForsakenUIHelper.Init(ui);
        GhoulUiHelper.Init(ghoulUI, player);

        ForsakenUIHelper.Refresh(player);
        GD.Print($"Character ID: {player.Character.Id}");
    }
}