using MegaCrit.Sts2.Core.Entities.Cards;
using System.Collections.Generic;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;

public abstract class PlagueCard : ForsakenModCard
{
    protected PlagueCard(
        int cost,
        CardType type,
        CardRarity rarity,
        TargetType target)
        : base(cost, type, rarity, target)
    {
    }

    // ----------------------------------
    // KEYWORDS ONLY (no behavior)
    // ----------------------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Virulent;
            yield return CardKeyword.Exhaust;
        }
    }
}