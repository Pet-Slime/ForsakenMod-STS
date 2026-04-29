using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Cards;
using Godot;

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
        GD.Print("[Forsaken] AfterCardPlayed PATCH FIRED");
        if (cardPlay?.Card == null)
            return;

        var card = cardPlay.Card;
        GD.Print($"[Forsaken] Card Played: {cardPlay.Card.GetType().Name}");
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
        if (card is RaiseCard raiseCard)
        {
            GD.Print("[Forsaken] RaiseCard detected");
            var creature = card.Owner?.Creature;

            if (creature == null)
                return;
            GD.Print($"[Forsaken] RaiseAmount: {raiseCard.RaiseAmount}");
            _ = RaiseHelper.ApplyRaise(
                choiceContext,
                creature,
                raiseCard.RaiseAmount
                
            );
        }
    }
}