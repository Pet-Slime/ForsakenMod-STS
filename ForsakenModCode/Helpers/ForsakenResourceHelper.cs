using System.Linq;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Cards;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class ForsakenResourceHelper
{
    // ------------------
    // VIRULENT (DISCARD)
    // ------------------
    public static int GetVirulentCount(Player player)
    {
        if (player == null)
            return 0;

        var discard = PileType.Discard.GetPile(player);
        if (discard?.Cards == null)
            return 0;

        // Copy to avoid mutation during iteration
        var cards = discard.Cards.ToList();

        return cards.Count(c =>
            c != null &&
            c.Keywords != null &&
            c.Keywords.Contains(ForsakenKeywords.Virulent));
    }

    // ------------------
    // VIRULENT (DRAW)
    // ------------------
    public static int GetVirulentDrawCount(Player player)
    {
        if (player == null)
            return 0;

        var draw = PileType.Draw.GetPile(player);
        if (draw?.Cards == null)
            return 0;

        var cards = draw.Cards.ToList();

        return cards.Count(c =>
            c != null &&
            c.Keywords != null &&
            c.Keywords.Contains(ForsakenKeywords.Virulent));
    }
}