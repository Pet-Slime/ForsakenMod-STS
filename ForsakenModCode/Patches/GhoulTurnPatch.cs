using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using ForsakenMod.ForsakenModCode.Ghouls;
using MegaCrit.Sts2.Core.Context;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch]
public static class GhoulTurnPatch
{
    // -------------------------------------------------
    // AFTER TURN END (PLAYER SIDE)
    // -------------------------------------------------
    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterTurnEnd))]
    [HarmonyPostfix]
    public static async void AfterTurnEnd_Postfix(
        CombatState combatState,
        CombatSide side)
    {
        if (side != CombatSide.Player)
            return;

        foreach (var player in combatState.Players)
        {
            var creature = player?.Creature;
            if (creature == null)
                continue;

            var queue = GhoulComponent.Get(creature);
            if (queue == null)
                continue;

            var ctx = new ThrowingPlayerChoiceContext();

            await queue.BeforeTurnEnd(ctx);
        }
    }
    // -------------------------------------------------
    // AFTER PLAYER TURN START
    // -------------------------------------------------
    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterPlayerTurnStart))]
    [HarmonyPostfix]
    public static void AfterPlayerTurnStart_Postfix(
        CombatState combatState,
        Player player)
    {
        var state = player?.PlayerCombatState;
        if (state == null)
            return;

        var creature = player.Creature;
        if (creature == null)
            return;

        var queue = GhoulComponent.Get(creature);
        if (queue == null)
            return;

        var ctx = new ThrowingPlayerChoiceContext();
        
        queue.AfterTurnStart(ctx).GetAwaiter().GetResult();
    }
}


