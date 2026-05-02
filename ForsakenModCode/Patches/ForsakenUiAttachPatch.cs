using System.Reflection;
using HarmonyLib;
using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// UI ATTACH
// =====================================================
[HarmonyPatch(typeof(NCombatUi), "Activate")]
public static class ForsakenUiAttachPatch
{
    private static bool _spawned = false;

    private static readonly FieldInfo? StateField =
        typeof(NCombatUi).GetField("_state", BindingFlags.Instance | BindingFlags.NonPublic);

    public static void Postfix(NCombatUi __instance)
    {
        if (_spawned)
            return;

        _spawned = true;

        GD.Print("[ForsakenUI] Attaching to NCombatUi");

        // ------------------
        // CREATE UI
        // ------------------
        var scene = GD.Load<PackedScene>(
            "res://ForsakenMod/scenes/creature_visuals/forsaken_resource_ui.tscn"
        );

        var ui = scene.Instantiate<Control>();

        // Attach directly to combat UI (correct layer)
        __instance.AddChild(ui);

        // ------------------
        // GET PLAYER 
        // ------------------
        var state = StateField?.GetValue(__instance) as CombatState;
        if (state == null)
        {
            GD.PrintErr("[ForsakenUI] CombatState not found");
            return;
        }

        var player = LocalContext.GetMe(state);
        if (player == null)
        {
            GD.PrintErr("[ForsakenUI] Player not found");
            return;
        }

        // ------------------
        // INIT UI
        // ------------------
        ForsakenUIHelper.Init(ui);

        // ------------------
        // FORCE INITIAL UPDATE
        // ------------------
        ForsakenUIHelper.Refresh(player);
    }

    // ------------------
    // RESET BETWEEN COMBATS
    // ------------------
    public static void Reset()
    {
        _spawned = false;

        ForsakenUIHelper.Clear();
    }

}

