using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Powers;


public sealed class
    ForsakenInevitabilityPower
    : ForsakenModPower
{
    public override
        PowerType
        Type
        => PowerType.Buff;

    public override
        PowerStackType
        StackType
        => PowerStackType.Counter;

    public override bool
        IsInstanced
        => true;

    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new BlockVar(
                    0,
                    ValueProp.Unpowered
                );
        }
    }

    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            yield return
                HoverTipFactory
                    .Static(
                        StaticHoverTip
                            .Block
                    );
        }
    }

    public void
        SetBlock(
            decimal block)
    {
        this.AssertMutable();

        this
            .DynamicVars
            .Block
            .BaseValue =
                block;
    }

    public override async Task
        AfterBlockCleared(
            Creature creature)
    {
        if (
            creature
            != this.Owner
        )
        {
            return;
        }

        this.Flash();

        await CreatureCmd
            .GainBlock(
                this.Owner,
                this
                    .DynamicVars
                    .Block,
                null
            );

        await PowerCmd
            .Decrement(
                this
            );
    }
}