using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Cards;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(typeof(Hook), "AfterCardPlayed")]
public static class ForsakenAfterCardPlayedPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        CombatState combatState,
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay?.Card == null)
            return;

        var card = cardPlay.Card;

        // ----------------------------------
        // PLAGUED
        // ----------------------------------
        _ = PlaguedHelper.TriggerIfPlagued(
            choiceContext,
            card
        );

        // ----------------------------------
        // RAISE
        // ----------------------------------
        if (card.Keywords.Contains(ForsakenKeywords.Raise)
            && card is RaiseCard raiseCard)
        {
            _ = RaiseHelper.ApplyRaise(
                choiceContext,
                card.Owner.Creature,
                raiseCard.RaiseValue
            );
        }
    }
}