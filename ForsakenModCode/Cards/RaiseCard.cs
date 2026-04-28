using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;

public abstract class RaiseCard : ForsakenModCard
{
    protected RaiseCard(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target)
    {
    }

    public abstract int RaiseAmount { get; }

    public int RaiseValue => RaiseAmount;

    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Raise;
        }
    }
}