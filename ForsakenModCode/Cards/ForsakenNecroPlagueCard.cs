
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using BaseLib.Utils;
using System;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;


namespace ForsakenMod.ForsakenModCode.Cards;

[Pool(typeof(TokenCardPool))]
public sealed class ForsakenNecroPlagueCard : PlagueCard
{
    private const int PlagueAmount = 3;
    private const int UpgradeAmount = 4;

    public ForsakenNecroPlagueCard()
        : base(
            cost: 3,
            type: CardType.Skill,
            rarity: CardRarity.Common,
            target: TargetType.AnyEnemy)
    {
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new CardsVar(1);
        }
    }

    private int CurrentPlague => this.IsUpgraded ? UpgradeAmount : PlagueAmount;

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        await PowerCmd.Apply<NecroticPlaguePower>(
            play.Target,
            CurrentPlague,
            this.Owner.Creature,
            this
        );
        
        await CardPileCmd.Draw(
            ctx,
            this.DynamicVars.Cards.BaseValue,
            this.Owner);
    }
    

}