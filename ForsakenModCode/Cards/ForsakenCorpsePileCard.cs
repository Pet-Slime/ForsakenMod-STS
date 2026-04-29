using BaseLib.Utils;
using ForsakenMod.ForsakenModCode.Cards;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace ForsakenMod.ForsakenModCode.Cards;


[Pool(typeof(TokenCardPool))]
public sealed class ForsakenCorpsePileCard : PlagueCard
{
    public ForsakenCorpsePileCard()
        : base(0, CardType.Skill, CardRarity.Token, TargetType.Self)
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
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            yield return HoverTipFactory.FromKeyword(ForsakenKeywords.Virulent);
        }
    }

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner?.Creature;
        if (creature == null)
            return;

        int raiseAmount = this.EnergyCost.GetResolved();

        if (raiseAmount <= 0)
            return;

        await RaiseHelper.ApplyRaise(
            ctx,
            creature,
            raiseAmount
        );
    }
}