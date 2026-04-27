using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;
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

    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Virulent;
            yield return CardKeyword.Exhaust;
        }
    }

    public override void AfterCreated()
    {
        base.AfterCreated();
        this.Drawn += OnDrawn;
    }

    private void OnDrawn()
    {
        TaskHelper.RunSafely(AutoPlayOnDraw());
    }

    private async Task AutoPlayOnDraw()
    {
        this.ExhaustOnNextPlay = true;

        await CardCmd.AutoPlay(
            new ThrowingPlayerChoiceContext(),
            this,
            null);
        
        await CardPileCmd.Draw(
            new ThrowingPlayerChoiceContext(),
            1,
            this.Owner);
    }

}
