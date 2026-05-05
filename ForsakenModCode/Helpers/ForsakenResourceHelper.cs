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
        var discard = PileType.Discard.GetPile(player);

        return discard.Cards.Count(c =>
            c.Keywords.Contains(ForsakenKeywords.Virulent));
    }

    // ------------------
    // VIRULENT (DRAW)
    // ------------------
    public static int GetVirulentDrawCount(Player player)
    {
        var draw = PileType.Draw.GetPile(player);

        return draw.Cards.Count(c =>
            c.Keywords.Contains(ForsakenKeywords.Virulent));
    }
}