using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(typeof(Hook), "AfterCardPlayed")]
public static class PlaguedAfterCardPlayedPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        CombatState combatState,
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        // Safety
        if (cardPlay?.Card == null)
            return;

        // Only trigger if the played card has Plagued
        _ = PlaguedHelper.TriggerIfPlagued(
            choiceContext,
            cardPlay.Card);
    }
}