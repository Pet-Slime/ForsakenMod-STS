using MegaCrit.Sts2.Core.Entities.Cards;
using System.Collections.Generic;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;

public abstract class PlagueCard : ForsakenModCard
{
    protected PlagueCard(
        int cost,
        TargetType target)
        : base(cost, CardType.Status, CardRarity.Status, target)
    {
    }

    public override bool CanBeGeneratedInCombat => false;

    protected override HashSet<CardTag> CanonicalTags => [ForsakenTags.Plague];

    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Virulent;
            yield return CardKeyword.Exhaust;
        }
    }
}