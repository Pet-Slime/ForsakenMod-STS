using System.Runtime.CompilerServices;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class
    CorruptedHelper
{
    private static readonly
        ConditionalWeakTable<
            CardModel,
            CorruptedState>
        Table =
            new();

    // -------------------------------------------------
    // GET OR CREATE
    // -------------------------------------------------
    public static CorruptedState
        GetOrCreate(
            CardModel card)
    {
        return
            Table.GetValue(
                card,
                _ =>
                    new CorruptedState()
            );
    }

    // -------------------------------------------------
    // GET
    // -------------------------------------------------
    public static CorruptedState?
        Get(
            CardModel card)
    {
        Table.TryGetValue(
            card,
            out var state
        );

        return state;
    }

    // -------------------------------------------------
    // GET AMOUNT
    // -------------------------------------------------
    public static int
        GetAmount(
            CardModel card)
    {
        return
            Get(
                card
            )
            ?.Amount
            ?? 0;
    }

    // -------------------------------------------------
    // APPLY
    // +X COST UNTIL PLAYED
    // -------------------------------------------------
    public static void
        Apply(
            CardModel card,
            int amount = 1)
    {
        if (
            amount <= 0
        )
        {
            return;
        }

        var state =
            GetOrCreate(
                card
            );

        // ------------------
        // STACK
        // ------------------
        state.Amount +=
            amount;

        // ------------------
        // COST
        // +X UNTIL PLAYED
        // ------------------
        card
            .EnergyCost
            .AddUntilPlayed(
                amount
            );

        // ------------------
        // KEYWORD
        // ------------------
        if (
            !card
                .Keywords
                .Contains(
                    ForsakenKeywords
                        .Corrupted
                )
        )
        {
            CardCmd
                .ApplyKeyword(
                    card,
                    ForsakenKeywords
                        .Corrupted
                );
        }
    }

    // -------------------------------------------------
    // REMOVE ALL
    // KEYWORD + STATE
    // COST CLEANS ITSELF
    // AFTER PLAY
    // -------------------------------------------------
    public static void
        RemoveAll(
            CardModel card)
    {
        card
            .RemoveKeyword(
                ForsakenKeywords
                    .Corrupted
            );

        Remove(
            card
        );
    }

    // -------------------------------------------------
    // REMOVE
    // -------------------------------------------------
    public static void
        Remove(
            CardModel card)
    {
        Table.Remove(
            card
        );
    }
}