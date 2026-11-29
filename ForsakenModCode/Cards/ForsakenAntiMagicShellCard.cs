using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenAntiMagicShellCard
    : ForsakenModCard
{
    private const int
        BaseBlock =
            8;

    private const int
        UpgradeBlock =
            1;

    public override bool
        GainsBlock
        => true;

    public
        ForsakenAntiMagicShellCard()
        : base(
            cost: 1,
            type: CardType.Skill,
            rarity: CardRarity.Common,
            target: TargetType.Self)
    {
    }

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new BlockVar(
                    BaseBlock,
                    ValueProp.Move
                );
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips => IsUpgraded
        ? [HoverTipFactory.FromPower<WeakPower>(), HoverTipFactory.FromPower<FrailPower>(),
            HoverTipFactory.FromPower<VulnerablePower>()]
        : [HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (Owner?.Creature is not { } creature)
            return;

        await CreatureCmd.GainBlock(creature, DynamicVars.Block, play);

        if (IsUpgraded && creature.HasPower<VulnerablePower>())
            await PowerCmd.Remove<VulnerablePower>(creature);
        if (IsUpgraded && creature.HasPower<FrailPower>())
            await PowerCmd.Remove<FrailPower>(creature);
        if (creature.HasPower<WeakPower>())
            await PowerCmd.Remove<WeakPower>(creature);
    }

    protected override bool ShouldGlowRedInternal => Owner?.Creature is { } creature
        && (creature.HasPower<WeakPower>()
            || (IsUpgraded && (creature.HasPower<VulnerablePower>() || creature.HasPower<FrailPower>())));

    protected override bool ShouldGlowGoldInternal
    {
        get
        {
            if (!IsUpgraded || Pile?.Type != PileType.Hand || Owner?.Creature is not { } creature)
                return false;

            int debuffCount = (creature.HasPower<WeakPower>() ? 1 : 0)
                + (creature.HasPower<VulnerablePower>() ? 1 : 0)
                + (creature.HasPower<FrailPower>() ? 1 : 0);
            return debuffCount >= 2;
        }
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(UpgradeBlock);
}
