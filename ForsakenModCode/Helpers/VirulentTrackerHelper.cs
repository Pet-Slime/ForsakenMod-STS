using System.Collections.Generic;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class
    VirulentTrackerHelper
{
    private static int
        _triggerCount;

    private static readonly
        List<CardModel>
        _discardedVirulent =
            new();

    // -------------------------------------------------
    // READ
    // -------------------------------------------------
    public static int
        GetTriggers()
    {
        return
            _triggerCount;
    }

    // -------------------------------------------------
    // GET DISCARDED
    // THIS TURN
    // -------------------------------------------------
    public static
        IReadOnlyList<CardModel>
        GetDiscardedVirulent()
    {
        return
            _discardedVirulent;
    }

    // -------------------------------------------------
    // MARK TRIGGERED
    // -------------------------------------------------
    public static void
        MarkTriggered()
    {
        _triggerCount++;
    }

    // -------------------------------------------------
    // MARK DISCARDED
    // -------------------------------------------------
    public static void
        MarkDiscarded(
            CardModel card)
    {
        if (
            !card.Keywords.Contains(
                ForsakenKeywords
                    .Virulent
            )
        )
        {
            return;
        }

        if (
            !_discardedVirulent
                .Contains(
                    card
                )
        )
        {
            _discardedVirulent
                .Add(
                    card
                );
        }
    }

    // -------------------------------------------------
    // RESET
    // -------------------------------------------------
    public static void
        Reset()
    {
        _triggerCount =
            0;

        _discardedVirulent
            .Clear();
    }
}