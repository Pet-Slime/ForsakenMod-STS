using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Helpers;
using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch]
public static class GhoulTurnPatch
{
    // -------------------------------------------------
    // AFTER TURN END (PLAYER SIDE)
    // -------------------------------------------------
    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterTurnEnd))]
    [HarmonyPostfix]
    public static void AfterTurnEnd_Postfix(
        CombatState combatState,
        CombatSide side)
    {
        if (side != CombatSide.Player)
            return;

        // Iterate all players (multiplayer safe)
        foreach (var player in combatState.Players)
        {
            var state = player.PlayerCombatState;
            if (state == null)
                continue;

            var creature = player?.Creature;
            if (creature == null)
                return;

            var queue = GhoulComponent.Get(creature);

            TaskHelper.RunSafely(
                queue.BeforeTurnEnd(new ThrowingPlayerChoiceContext())
            );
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

        var creature = player?.Creature;
        if (creature == null)
            return;

        var queue = GhoulComponent.Get(creature);
        if (queue == null)
            return;

        TaskHelper.RunSafely(
            queue.AfterTurnStart(new ThrowingPlayerChoiceContext())
        );
    }
}