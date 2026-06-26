using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Interfaces;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenCorpseWallCard
    : ForsakenModCard,
      IGoldGlowProvider
{
    private const int
        UpgradeBlock =
            4;

    public override bool
        GainsBlock
        => true;

    public
        ForsakenCorpseWallCard()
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
                new GhoulBlockVar();
        }
    }

    // -------------------------------------------------
    // GOLD GLOW
    // 10+ BLOCK
    // -------------------------------------------------
    public bool
        ShouldApplyGoldGlow(
            CardModel card)
    {
        return
            this
                .DynamicVars[
                    GhoulBlockVar
                        .Key
                ]
                .IntValue
            >= 10;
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

        int block =
            this
                .DynamicVars[
                    GhoulBlockVar
                        .Key
                ]
                .IntValue;

        if (
            this.IsUpgraded
        )
        {
            block +=
                UpgradeBlock;
        }

        await CreatureCmd
            .GainBlock(
                creature,
                block,
                ValueProp.Move,
                play
            );
    }

    // -------------------------------------------------
    // RED GLOW
    // NO ACTIVE GHOULS
    // -------------------------------------------------
    protected override bool
        ShouldGlowRedInternal
    {
        get
        {
            var creature =
                this.Owner
                    ?.Creature;

            if (
                creature == null
            )
            {
                return true;
            }

            var queue =
                GhoulComponent
                    .Get(
                        creature
                    );

            return
                queue == null
                ||
                queue.TotalRaise
                <= 0;
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        // Upgrade handled
        // directly in OnPlay.
    }
}