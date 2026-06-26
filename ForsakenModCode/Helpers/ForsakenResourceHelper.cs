using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Cards;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class ForsakenResourceHelper
{
    // -------------------------------------------------
    // VIRULENT (DISCARD)
    // -------------------------------------------------
    public static int GetVirulentCount(Player player)
    {
        return CountVirulentInPile(
            PileType.Discard.GetPile(player)
        );
    }

    // -------------------------------------------------
    // VIRULENT (DRAW)
    // -------------------------------------------------
    public static int GetVirulentDrawCount(Player player)
    {
        return CountVirulentInPile(
            PileType.Draw.GetPile(player)
        );
    }

    // -------------------------------------------------
    // CORE COUNTER (SAFE + NO ALLOC)
    // -------------------------------------------------
    private static int CountVirulentInPile(CardPile? pile)
    {
        if (pile == null || pile.Cards == null)
            return 0;

        int count = 0;

        // Use indexed loop → safer against mutation than LINQ
        var cards = pile.Cards;

        for (int i = 0; i < cards.Count; i++)
        {
            var card = cards[i];
            if (card == null)
                continue;

            var keywords = card.Keywords;
            if (keywords == null)
                continue;

            if (keywords.Contains(ForsakenKeywords.Virulent))
                count++;
        }

        return count;
    }
}