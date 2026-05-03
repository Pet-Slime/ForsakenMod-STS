using System.Reflection;
using HarmonyLib;
using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;

using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// UI ATTACH
// =====================================================
[HarmonyPatch(typeof(NCombatUi), "Activate")]
public static class ForsakenUiAttachPatch
{
    private static readonly FieldInfo? StateField =
        typeof(NCombatUi).GetField("_state", BindingFlags.Instance | BindingFlags.NonPublic);

    public static void Postfix(NCombatUi __instance)
    {
        GD.Print("[ForsakenUI] Attaching to NCombatUi");

        // ------------------
        // PREVENT DUPLICATES (REAL CHECK)
        // ------------------
        foreach (var child in __instance.GetChildren())
        {
            if (child is Control c && c.Name == "ForsakenResourceUI")
                return;
        }

        // ------------------
        // CREATE UI
        // ------------------
        var scene = GD.Load<PackedScene>(
            "res://ForsakenMod/scenes/creature_visuals/forsaken_resource_ui.tscn"
        );

        var ui = scene.Instantiate<Control>();
        ui.Name = "ForsakenResourceUI";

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
        // FIRST UPDATE
        // ------------------
        ForsakenUIHelper.Refresh(player);
    }
    private static async void CallDeferredRefresh(Player player)
    {
        await Task.Yield(); // wait 1 frame
        ForsakenUIHelper.Refresh(player);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardChangedPiles))]
public static class ForsakenAfterCardChangedPilesPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        IRunState runState,
        CombatState? combatState,
        CardModel card,
        PileType oldPile,
        AbstractModel? source)
    {
        if (combatState == null || card?.Owner == null)
            return;

        var player = card.Owner;

        var newPile = card.Pile?.Type;

        if (newPile == PileType.Discard || newPile == PileType.Exhaust)
        {
            ForsakenUIHelper.Refresh(player);
        }
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterTurnEnd))]
public static class ForsakenAfterTurnEndPatch
{
    [HarmonyPostfix]
    public static void Postfix(CombatState combatState, CombatSide side)
    {
        var player = combatState?.Players?.FirstOrDefault();
        if (player == null)
            return;

        ForsakenUIHelper.Refresh(player);
    }
}