using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Helpers;

/// <summary>
/// Helper methods for effects that discard cards
/// and use their total cost as a value.
/// </summary>
public static class
    DiscardValueHelper
{
    // -------------------------------------------------
    // DISCARD VALUE
    // -------------------------------------------------
    public static int
        GetDiscardValue(
            CardModel card)
    {
        // X-cost cards contribute 0
        if (
            card
                .EnergyCost
                .CostsX
        )
        {
            return 0;
        }

        int cost;

        // Use TRUE resolved cost in combat
        if (
            card.CombatState
            != null
        )
        {
            cost =
                card
                    .EnergyCost
                    .GetResolved();
        }
        else
        {
            cost =
                card
                    .EnergyCost
                    .GetWithModifiers(
                        CostModifiers.All
                    );
        }

        return
            cost < 0
                ? 0
                : cost;
    }

    // -------------------------------------------------
    // DISCARD + SUM
    // -------------------------------------------------
    public static async Task<int>
        DiscardAndSum(
            PlayerChoiceContext ctx,
            Player owner,
            int maxCards,
            AbstractModel? source =
                null)
    {
        var hand =
            owner
                .Piles
                .First(
                    p =>
                        p.Type
                        ==
                        PileType.Hand
                );

        if (
            hand.Cards.Count
            == 0
        )
        {
            return 0;
        }

        int allowed =
            System.Math.Min(
                maxCards,
                hand.Cards.Count
            );

        if (
            allowed <= 0
        )
        {
            return 0;
        }

        var selected =
            await CardSelectCmd
                .FromHandForDiscard(
                    ctx,
                    owner,
                    new CardSelectorPrefs(
                        CardSelectorPrefs
                            .DiscardSelectionPrompt,
                        0,
                        allowed
                    ),
                    null!,
                    source!
                );

        int total =
            0;

        foreach (
            var card
            in selected
        )
        {
            total +=
                GetDiscardValue(
                    card
                );

            await CardCmd
                .Discard(
                    ctx,
                    card
                );

            // ------------------
            // DARK WHISPERS
            // ------------------
            var creature =
                owner
                    ?.Creature;

            if (
                creature
                != null
            )
            {
                var darkWhispers =
                    creature
                        .GetPower<
                            ForsakenDarkWhispersPower>();

                if (
                    darkWhispers
                    != null
                )
                {
                    await darkWhispers
                        .OnCardDiscarded(
                            ctx,
                            card
                        );
                }
            }
        }

        return total;
    }

    // -------------------------------------------------
    // DISCARD UNTIL TOTAL
    // -------------------------------------------------
    public static async Task<int>
        DiscardUntilTotal(
            PlayerChoiceContext ctx,
            Player owner,
            int minimumTotal,
            AbstractModel? source =
                null)
    {
        var hand =
            owner
                .Piles
                .First(
                    p =>
                        p.Type
                        ==
                        PileType.Hand
                );

        if (
            hand.Cards.Count
            == 0
        )
        {
            return 0;
        }

        int runningTotal =
            0;

        while (
            runningTotal
            <
            minimumTotal
            &&
            hand.Cards.Count
            > 0
        )
        {
            var selected =
                await CardSelectCmd
                    .FromHandForDiscard(
                        ctx,
                        owner,
                        new CardSelectorPrefs(
                            CardSelectorPrefs
                                .DiscardSelectionPrompt,
                            1,
                            1
                        ),
                        null!,
                        source!
                    );

            var card =
                selected
                    .FirstOrDefault();

            if (
                card == null
            )
            {
                break;
            }

            runningTotal +=
                GetDiscardValue(
                    card
                );

            await CardCmd
                .Discard(
                    ctx,
                    card
                );

            // ------------------
            // DARK WHISPERS
            // ------------------
            var creature =
                owner
                    ?.Creature;

            if (
                creature
                != null
            )
            {
                var darkWhispers =
                    creature
                        .GetPower<
                            ForsakenDarkWhispersPower>();

                if (
                    darkWhispers
                    != null
                )
                {
                    await darkWhispers
                        .OnCardDiscarded(
                            ctx,
                            card
                        );
                }
            }
        }

        return runningTotal;
    }

    // -------------------------------------------------
    // DISCARD CARDS
    // -------------------------------------------------
    public static async Task<
        List<CardModel>>
        DiscardCards(
            PlayerChoiceContext ctx,
            Player owner,
            int maxCards,
            AbstractModel? source =
                null)
    {
        var hand =
            owner
                .Piles
                .First(
                    p =>
                        p.Type
                        ==
                        PileType.Hand
                );

        if (
            hand.Cards.Count
            == 0
        )
        {
            return [];
        }

        int allowed =
            System.Math.Min(
                maxCards,
                hand.Cards.Count
            );

        if (
            allowed <= 0
        )
        {
            return [];
        }

        var selected =
            (
                await CardSelectCmd
                    .FromHandForDiscard(
                        ctx,
                        owner,
                        new CardSelectorPrefs(
                            CardSelectorPrefs
                                .DiscardSelectionPrompt,
                            0,
                            allowed
                        ),
                        null!,
                        source!
                    )
            )
            .ToList();

        foreach (
            var card
            in selected
        )
        {
            await CardCmd
                .Discard(
                    ctx,
                    card
                );

            // ------------------
            // DARK WHISPERS
            // ------------------
            var creature =
                owner
                    ?.Creature;

            if (
                creature
                != null
            )
            {
                var darkWhispers =
                    creature
                        .GetPower<
                            ForsakenDarkWhispersPower>();

                if (
                    darkWhispers
                    != null
                )
                {
                    await darkWhispers
                        .OnCardDiscarded(
                            ctx,
                            card
                        );
                }
            }
        }

        return
            selected;
        
    }
}