using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenDeathPactCard : ForsakenModCard
{
    public ForsakenDeathPactCard()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    // Hover tip for plating
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<PlatingPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay cardPlay)
    {
        var creature = this.Owner.Creature;

        int value = await GhoulHelper.ConsumeGhoul(ctx, creature);

        if (value <= 0)
            return;

        await PowerCmd.Apply<PlatingPower>(
            creature,
            value,
            creature,
            this
        );
    }
    
    protected override bool ShouldGlowRedInternal =>
        this.Owner?.Creature == null ||
        !GhoulHelper.HasGhoul(this.Owner.Creature);

    protected override void OnUpgrade()
    {
        this.EnergyCost.UpgradeBy(-1);
    }
}