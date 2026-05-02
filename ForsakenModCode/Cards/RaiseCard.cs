using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public abstract class RaiseCard : ForsakenModCard
{
    protected RaiseCard(
        int cost,
        CardType type,
        CardRarity rarity,
        TargetType target)
        : base(cost, type, rarity, target)
    {
    }

    // ------------------
    // BASE VALUE (for initialization only)
    // ------------------
    protected abstract int BaseRaise { get; }

    // ------------------
    // ACCESSOR (used everywhere)
    // ------------------
    public int Raise => this.DynamicVars["Raise"].IntValue;

    // ------------------
    // KEYWORDS
    // ------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Raise;
        }
    }

    // ------------------
    // DYNAMIC VAR
    // ------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new RaiseDynamicVar(BaseRaise);
        }
    }
}