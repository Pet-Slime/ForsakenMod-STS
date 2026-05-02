using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Helpers;
using Godot;

using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// AFTER CARD PLAYED (PLAGUED + RAISE + UI)
// =====================================================
[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardPlayed))]
public static class ForsakenAfterCardPlayedPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        CombatState combatState,
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var card = cardPlay?.Card;
        if (card == null)
            return;

        var creature = card.Owner?.Creature;

        GD.Print($"[Forsaken] Played: {card.GetType().Name}");

        // ------------------
        // PLAGUED
        // ------------------
        bool hasPlaguedKeyword =
            card.Keywords.Contains(ForsakenKeywords.Plagued);

        bool hasAuraPlagued =
            creature?.GetPower<ForsakenUnholyAuraPower>() != null
            && card.Type == CardType.Attack;

        if (hasPlaguedKeyword || hasAuraPlagued)
        {
            TaskHelper.RunSafely(
                PlaguedHelper.TriggerIfPlagued(choiceContext, card)
            );
        }

        // ------------------
        // RAISE
        // ------------------
        if (card.Keywords.Contains(ForsakenKeywords.Raise) && creature != null)
        {
            if (card.DynamicVars.TryGetValue("Raise", out var raiseVar))
            {
                int amount = raiseVar.IntValue;

                if (amount > 0)
                {
                    GD.Print($"[Raise] Triggered: {amount}");

                    TaskHelper.RunSafely(
                        RaiseHelper.ApplyRaise(
                            choiceContext,
                            creature,
                            amount
                        )
                    );
                }
            }
            else
            {
                GD.Print("[Raise] Keyword present but no Raise var found.");
            }
        }

        // ------------------
        // UI UPDATE
        // ------------------
        if (card.Owner != null)
        {
            ForsakenUIHelper.Refresh(card.Owner);
        }
    }
}