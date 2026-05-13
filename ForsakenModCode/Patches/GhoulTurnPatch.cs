using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Helpers;

using ForsakenMod.ForsakenModCode.Ghouls;
using Godot;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch]
public static class GhoulTurnPatch
{
    // -------------------------------------------------
    // AFTER TURN END (PLAYER SIDE)
    // -------------------------------------------------
    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterTurnEnd))]
    [HarmonyPrefix]
    public static void AfterTurnEnd_Prefix(
        CombatState combatState,
        CombatSide side)
    {
        GD.Print(
            "[GHOUL] TURN PATCH FIRED"
        );

        if (side != CombatSide.Player)
            return;

        foreach (var player in combatState.Players)
        {
            var creature =
                player?.Creature;

            if (creature == null)
                continue;

            var queue =
                GhoulComponent.Get(
                    creature
                );

            if (queue == null)
                continue;

            TaskHelper.RunSafely(
                queue.BeforeTurnEnd(
                    new ThrowingPlayerChoiceContext()
                )
            );
        }
    }

    // -------------------------------------------------
    // COMBAT END RESET
    // -------------------------------------------------
    [HarmonyPatch(typeof(Hook), nameof(Hook.AfterCombatEnd))]
    public static class GhoulCombatEndPatch
    {
        [HarmonyPostfix]
        public static void Postfix(
            CombatState combatState)
        {
            GD.Print(
                "[GHOUL] AfterCombatEnd fired"
            );

            if (combatState == null)
                return;

            foreach (
                var player
                in combatState.Players
            )
            {
                var creature =
                    player?.Creature;

                if (creature == null)
                    continue;

                var queue =
                    GhoulComponent.Get(
                        creature
                    );

                if (queue == null)
                {
                    GD.Print(
                        "[GHOUL] No queue found"
                    );

                    continue;
                }

                queue.ResetForCombatEnd();
            }
        }
    }
}