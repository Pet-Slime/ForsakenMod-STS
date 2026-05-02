using System.Linq;
using ForsakenMod.ForsakenModCode.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class ForsakenResourceHelper
{
    // ------------------
    // VIRULENT COUNT
    // ------------------
    public static int GetVirulentCount(Player player)
    {
        var discard = PileType.Discard.GetPile(player);

        return discard.Cards.Count(c =>
            c.Keywords.Contains(ForsakenKeywords.Virulent));
    }

    // ------------------
    // CORPSE TOTAL VALUE
    // ------------------
    public static int GetCorpseTotal(Player player)
    {
        var discard = PileType.Discard.GetPile(player);

        return discard.Cards
            .OfType<ForsakenCorpsePileCard>()
            .Sum(c => c.RaiseAmount);
    }
}