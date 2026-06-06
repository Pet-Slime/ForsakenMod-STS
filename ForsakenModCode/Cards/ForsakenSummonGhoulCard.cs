using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Ghouls;
using MegaCrit.Sts2.Core.Commands;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenSummonGhoulCard
    : ForsakenModCard
{
    private const int
        BaseDamage =
            4;

    private const int
        BaseEmpower =
            1;

    private const int
        UpgradeEmpower =
            1;

    public
        ForsakenSummonGhoulCard()
        : base(
            cost: 0,
            type: CardType.Attack,
            rarity: CardRarity.Uncommon,
            target: TargetType.AnyEnemy)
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
                new DamageVar(
                    BaseDamage,
                    ValueProp.Move
                );

            yield return
                new DynamicVar(
                    "Empower",
                    BaseEmpower
                );
        }
    }

    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override
        IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {
            yield return
                ForsakenKeywords
                    .Empower;
            yield return
                ForsakenKeywords
                    .Raise;
        }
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

        if (
            play.Target
            is not
            {
                IsAlive: true
            } target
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
        // OPEN SLOTS
        // ------------------
        int openSlots =
            queue.Capacity
            -
            queue.Ghouls.Count;

        // ------------------
        // EMPOWER
        // X VALUE
        // ------------------
        int xValue =
            await DiscardValueHelper
                .DiscardAndSum(
                    ctx,
                    this.Owner,
                    this
                        .DynamicVars[
                            "Empower"
                        ]
                        .IntValue,
                    this
                );

        // ------------------
        // DAMAGE
        // 4 + X
        // ------------------
        decimal damage =
            this
                .DynamicVars
                .Damage
                .BaseValue
            +
            xValue;

        await DamageCmd
            .Attack(
                damage
            )
            .FromCard(
                this
            )
            .Targeting(
                target
            )
            .WithHitFx(
                "vfx/vfx_attack_slash"
            )
            .Execute(
                ctx
            );

        // ------------------
        // RAISE X
        // INTO OPEN SLOTS
        // ------------------
        if (
            xValue > 0
            &&
            openSlots > 0
        )
        {
            await RaiseHelper
                .RaiseMultiple(
                    creature,
                    ctx,
                    xValue,
                    openSlots
                );
        }
    }

    // -------------------------------------------------
    // RED GLOW IF FULL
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
                return false;
            }

            var queue =
                GhoulComponent
                    .Get(
                        creature
                    );

            if (
                queue == null
            )
            {
                return false;
            }

            return
                queue.Ghouls.Count
                >=
                queue.Capacity;
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars[
                "Empower"
            ]
            .UpgradeValueBy(
                UpgradeEmpower
            );
    }
}
