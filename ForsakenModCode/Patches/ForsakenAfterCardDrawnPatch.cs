using System.Threading;
using System.Threading.Tasks;

using HarmonyLib;
using Godot;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// AFTER CARD DRAWN
// VIRULENT + UI SAFE
// =====================================================
[HarmonyPatch(
    typeof(Hook),
    nameof(Hook.AfterCardDrawn)
)]
public static class
    ForsakenAfterCardDrawnPatch
{
    // -------------------------------------------------
    // VIRULENT QUEUE
    // Prevent race conditions when
    // many Virulent cards trigger
    // -------------------------------------------------
    private static readonly
        SemaphoreSlim
        VirulentSemaphore =
            new(
                1,
                1
            );

    [HarmonyPostfix]
    public static void
        Postfix(
            CombatState? combatState,
            PlayerChoiceContext choiceContext,
            CardModel card,
            bool fromHandDraw)
    {
        var owner =
            card.Owner;

        if (
            owner == null
        )
        {
            return;
        }

        // ------------------
        // VIRULENT
        // ------------------
        if (
            card
                .Keywords
                .Contains(
                    ForsakenKeywords
                        .Virulent
                )
        )
        {
            GD.Print(
                $"[Virulent] Queued: {card.GetType().Name}"
            );

            // ------------------
            // TRACK TRIGGER
            // ------------------
            VirulentTrackerHelper
                .MarkTriggered();

            TaskHelper
                .RunSafely(
                    AutoPlayAndRefresh(
                        card
                    )
                );

            return;
        }

        // ------------------
        // NORMAL DRAW
        // ------------------
        ForsakenUIHelper
            .Refresh(
                owner
            );

        GhoulUiHelper
            .Refresh();
    }

    // =====================================================
    // VIRULENT AUTO-PLAY FLOW
    // =====================================================
    private static async Task
        AutoPlayAndRefresh(
            CardModel card)
    {
        await VirulentSemaphore
            .WaitAsync();

        try
        {
            var owner =
                card.Owner;

            if (
                owner == null
            )
            {
                return;
            }

            // ------------------
            // CARD MAY HAVE
            // MOVED ALREADY
            // ------------------
            if (
                card.Pile?.Type
                !=
                PileType.Hand
            )
            {
                return;
            }

            card.ExhaustOnNextPlay =
                true;

            GD.Print(
                $"[Virulent] Auto-playing: {card.GetType().Name}"
            );

            // ------------------
            // AUTO PLAY
            // ------------------
            await CardCmd
                .AutoPlay(
                    new ThrowingPlayerChoiceContext(),
                    card,
                    null
                );
            // ------------------
// PANDEMIC
// VIRULENT PLAYED
// ------------------
            var creature =
                owner
                    .Creature;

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
                        new ThrowingPlayerChoiceContext(),
                        card
                    );
            }

            // ------------------
            // CHECK COMBAT END
            // ------------------
            await CombatManager
                .Instance
                .CheckWinCondition();

            if (
                !CombatManager
                    .Instance
                    .IsInProgress
            )
            {
                return;
            }

            // ------------------
            // REPLACEMENT DRAW
            // ------------------
            await CardPileCmd
                .Draw(
                    new ThrowingPlayerChoiceContext(),
                    1,
                    owner
                );

            // ------------------
            // FINAL UI REFRESH
            // ------------------
            ForsakenUIHelper
                .Refresh(
                    owner
                );

            GhoulUiHelper
                .Refresh();
        }
        finally
        {
            VirulentSemaphore
                .Release();
        }
    }
}