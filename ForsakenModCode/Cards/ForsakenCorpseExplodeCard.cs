using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenCorpseExplodeCard : ForsakenModCard
{
    public ForsakenCorpseExplodeCard()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<CorpseExplodePower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner.Creature;

        // Apply the AoE modifier
        await PowerCmd.Apply<CorpseExplodePower>(
            creature,
            1,
            creature,
            this
        );

        // Raise 4
        await RaiseHelper.ApplyRaise(ctx, creature, 4);
    }

    protected override void OnUpgrade()
    {
        // Increase raise value
        // You could also make this stack or reduce cost
    }
}