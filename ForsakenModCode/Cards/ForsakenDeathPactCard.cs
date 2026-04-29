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
    private const int BaseRaise = 4;
    private const int UpgradeRaise = 3; // 4 → 7

    public ForsakenDeathPactCard()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    // -------------------------------------------------
    // HOVERTIPS
    // -------------------------------------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<PlatingPower>()
    ];

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay cardPlay)
    {
        var creature = this.Owner?.Creature;

        if (creature == null)
            return;

        // ---------------------------------------------
        // 1. CONSUME GHOUL → PLATING
        // ---------------------------------------------
        int value = await GhoulHelper.ConsumeGhoul(ctx, creature);

        if (value > 0)
        {
            await PowerCmd.Apply<PlatingPower>(
                creature,
                value,
                creature,
                this
            );
        }

        // ---------------------------------------------
        // 2. APPLY RAISE
        // ---------------------------------------------
        int raiseAmount = BaseRaise + (this.IsUpgraded ? UpgradeRaise : 0);

        await RaiseHelper.ApplyRaise(
            ctx,
            creature,
            raiseAmount
        );
    }
    
    // -------------------------------------------------
    // GLOW
    // -------------------------------------------------
    protected override bool ShouldGlowRedInternal =>
        this.Owner?.Creature == null ||
        !GhoulHelper.HasGhoul(this.Owner.Creature);

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.AddKeyword(CardKeyword.Retain);
    }
}