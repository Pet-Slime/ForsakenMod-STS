using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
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
    ForsakenShallowGraveCard
    : ForsakenModCard,
      IGoldGlowProvider
{
    private const int
        DiscardThreshold =
            5;

    private const int
        BaseDamage =
            5;

    private const int
        UpgradeDamage =
            2;

    private const int
        BaseRaise =
            2;

    private const int
        UpgradeRaise =
            2;

    public
        ForsakenShallowGraveCard()
        : base(
            0,
            CardType.Attack,
            CardRarity.Common,
            TargetType.AnyEnemy)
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
            foreach (
                var variable
                in base
                    .CanonicalVars
            )
            {
                yield return
                    variable;
            }

            yield return
                new DamageVar(
                    BaseDamage,
                    ValueProp.Move
                );

            yield return
                new RaiseDynamicVar(
                    BaseRaise
                );
        }
    }

    // -------------------------------------------------
    // GOLD GLOW
    // -------------------------------------------------
    public bool
        ShouldApplyGoldGlow(
            CardModel card)
    {
        return
            GetDiscardCount()
            >=
            DiscardThreshold;
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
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

        // -----------------------------
        // DAMAGE
        // -----------------------------
        await DamageCmd
            .Attack(
                this
                    .DynamicVars
                    .Damage
                    .BaseValue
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

        // -----------------------------
        // REQUIRE THRESHOLD
        // -----------------------------
        if (
            GetDiscardCount()
            <
            DiscardThreshold
        )
        {
            return;
        }

        // -----------------------------
        // RAISE
        // -----------------------------
        int raiseAmount =
            this
                .DynamicVars[
                    RaiseDynamicVar
                        .Key
                ]
                .IntValue;

        var queue =
            GhoulComponent
                .GetOrCreate(
                    this.Owner
                        .Creature
                );

        await queue
            .Channel(
                new GhoulModel(
                    raiseAmount
                ),
                ctx
            );
    }

    // -------------------------------------------------
    // HELPERS
    // COUNT DISCARD
    // WITHOUT THIS CARD
    // -------------------------------------------------
    private int
        GetDiscardCount()
    {
        return
            PileType
                .Discard
                .GetPile(
                    this.Owner
                )
                .Cards
                .Count(
                    c =>
                        c != this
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
            .Damage
            .UpgradeValueBy(
                UpgradeDamage
            );

        this
            .DynamicVars[
                RaiseDynamicVar
                    .Key
            ]
            .UpgradeValueBy(
                UpgradeRaise
            );
    }
}