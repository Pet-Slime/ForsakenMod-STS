using System.Linq;
using System.Threading.Tasks;

using HarmonyLib;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// AFTER CARD PLAYED
// PLAGUED + PANDEMIC + UI
// =====================================================
[HarmonyPatch(
    typeof(Hook),
    nameof(Hook.AfterCardPlayed)
)]
public static class
    ForsakenAfterCardPlayedPatch
{
    [HarmonyPostfix]
    public static void
        Postfix(
            ICombatState combatState,
            PlayerChoiceContext choiceContext,
            CardPlay cardPlay)
    {
        _ =
            PostfixImpl(
                choiceContext,
                cardPlay
            );
    }

    private static async Task
        PostfixImpl(
            PlayerChoiceContext choiceContext,
            CardPlay cardPlay)
    {
        var card =
            cardPlay?.Card;

        if (
            card == null
        )
        {
            return;
        }

        var player =
            card.Owner;

        var creature =
            player.Creature;

        // ------------------
        // PLAGUED
        // ------------------
        bool isPlagued =
            card.Keywords.Contains(
                ForsakenKeywords.Plagued
            )
            ||
            card.CanonicalKeywords.Contains(
                ForsakenKeywords.Plagued
            );

        if (
            isPlagued
        )
        {
            await PlaguedHelper
                .TriggerIfPlagued(
                    choiceContext,
                    card
                );
        }

        // ------------------
        // PANDEMIC
        // ON VIRULENT PLAY
        // ------------------
        bool isVirulent =
            card.Keywords.Contains(
                ForsakenKeywords.Virulent
            )
            ||
            card.CanonicalKeywords.Contains(
                ForsakenKeywords.Virulent
            );

        if (
            isVirulent
        )
        {
            foreach (
                var power
                in creature.Powers
                    .OfType<
                        ForsakenPandemicPower>()
            )
            {
                await power
                    .OnVirulentPlayed(
                        choiceContext,
                        card
                    );
            }
        }

        // ------------------
        // UI REFRESH
        // ------------------
        ForsakenUIHelper
            .Refresh(
                player
            );
    }
}