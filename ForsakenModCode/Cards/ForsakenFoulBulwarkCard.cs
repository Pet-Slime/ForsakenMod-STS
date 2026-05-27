using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Extensions;
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Interfaces;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenFoulBulwarkCard
    : ForsakenModCard,
      IGoldGlowProvider
{
    private const int
        BaseRaise =
            4;

    private const int
        UpgradeRaise =
            2;

    public override bool
        GainsBlock
        => true;

    public
        ForsakenFoulBulwarkCard()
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
                new RaiseDynamicVar(
                    BaseRaise
                );
        }
    }

    // -------------------------------------------------
    // GOLD GLOW
    // BETTER THAN BASELINE
    // -------------------------------------------------
    public bool
        ShouldApplyGoldGlow(
            CardModel card)
    {
        var creature =
            this.Owner
                ?.Creature;

        if (
            creature == null
        )
        {
            return false;
        }

        var queue =
            GhoulComponent
                .Get(
                    creature
                );

        if (
            queue == null
            ||
            queue.Ghouls.Count
            == 0
        )
        {
            return false;
        }

        int raise =
            RaiseHelper
                .GetModifiedRaise(
                    creature,
                    this
                        .DynamicVars
                        .Raise()
                        .IntValue
                );

        int largest =
            queue
                .Ghouls
                .Max(
                    g =>
                        g.Stacks
                );

        return
            largest
            >
            raise;
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        var creature =
            this.Owner
                ?.Creature;

        if (
            creature == null
        )
        {
            return;
        }

        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        // ------------------
        // CONSUME LARGEST
        // ------------------
        int stacks =
            await queue
                .ConsumeLargestGhoul(
                    ctx
                );

        if (
            stacks <= 0
        )
        {
            return;
        }

        // ------------------
        // CREATE
        // REPLACEMENT GHOUL
        // ------------------
        await RaiseHelper
            .Raise(
                creature,
                ctx,
                this
                    .DynamicVars
                    .Raise()
                    .IntValue
            );

        // ------------------
        // DOUBLE BLOCK
        // ------------------
        decimal block =
            stacks
            * 2;

        await CreatureCmd
            .GainBlock(
                creature,
                block,
                ValueProp.Move,
                play
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars
            .Raise()
            .UpgradeValueBy(
                UpgradeRaise
            );
    }
}