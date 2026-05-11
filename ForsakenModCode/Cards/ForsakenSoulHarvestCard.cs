using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenSoulHarvestCard
    : ForsakenModCard
{
    private const int BaseEnergy = 5;
    private const int UpgradeEnergy = 1;

    public ForsakenSoulHarvestCard()
        : base(
            3,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return new EnergyVar(
                BaseEnergy
            );
        }
    }

    // -------------------------------------------------
    // RED GLOW
    // -------------------------------------------------
    protected override bool
        ShouldGlowRedInternal
    {
        get
        {
            var creature =
                this.Owner?.Creature;

            if (creature == null)
                return false;

            var queue =
                GhoulComponent.Get(
                    creature
                );

            return queue == null
                || queue.Ghouls.Count == 0;
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature =
            this.Owner?.Creature;

        if (creature == null)
            return;

        var queue =
            GhoulComponent.Get(
                creature
            );

        if (
            queue == null
            || queue.Ghouls.Count == 0
        )
        {
            return;
        }

        // ------------------
        // CONSUME GHOUL
        // ------------------
        await queue
            .ConsumeLargestGhoul(
                ctx
            );

        // ------------------
        // GAIN ENERGY
        // ------------------
        await PlayerCmd
            .GainEnergy(
                this.DynamicVars
                    .Energy
                    .IntValue,
                this.Owner
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars
            .Energy
            .UpgradeValueBy(
                UpgradeEnergy
            );
    }
}