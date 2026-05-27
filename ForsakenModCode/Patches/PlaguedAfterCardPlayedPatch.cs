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
using Godot;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// AFTER CARD PLAYED
// PLAGUED + PANDEMIC + CORRUPTED + UI
// =====================================================
[HarmonyPatch(
    typeof(Hook),
    nameof(Hook.AfterCardPlayed)
)]
public static class
    ForsakenAfterCardPlayedPatch
{
    [HarmonyPostfix]
    public static async Task
        Postfix(
            CombatState combatState,
            PlayerChoiceContext ctx,
            CardPlay cardPlay)
    {
        var card =
            cardPlay
                ?.Card;

        if (
            card == null
        )
        {
            return;
        }

        var player =
            card.Owner;

        if (
            player == null
        )
        {
            return;
        }

        var creature =
            player
                .Creature;

        if (
            creature == null
        )
        {
            return;
        }
// ------------------
// CLEAR CORRUPTED
// ON PLAY
// ------------------
        if (
            CorruptedHelper
                .GetAmount(
                    card
                )
            > 0
        )
        {
            CorruptedHelper
                .RemoveAll(
                    card
                );
        }
        // ------------------
        // PLAGUED
        // ------------------
        bool isPlagued =
            card
                .Keywords
                .Contains(
                    ForsakenKeywords
                        .Plagued
                )
            ||
            card
                .CanonicalKeywords
                .Contains(
                    ForsakenKeywords
                        .Plagued
                );

        if (
            isPlagued
        )
        {
            await PlaguedHelper
                .TriggerIfPlagued(
                    ctx,
                    card
                );
        }

        // ------------------
        // PANDEMIC
        // ON VIRULENT PLAY
        // ------------------
        bool isVirulent =
            card
                .Keywords
                .Contains(
                    ForsakenKeywords
                        .Virulent
                )
            ||
            card
                .CanonicalKeywords
                .Contains(
                    ForsakenKeywords
                        .Virulent
                );

        if (
            isVirulent
        )
        {
            foreach (
                var power
                in creature
                    .Powers
                    .OfType<
                        ForsakenPandemicPower>()
            )
            {
                await power
                    .OnVirulentPlayed(
                        ctx,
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