using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenPlagueBurstCard
    : ForsakenModCard
{
    private const string
        SplashDamageKey =
            "Splash";

    public
        ForsakenPlagueBurstCard()
        : base(
            1,
            CardType.Attack,
            CardRarity.Uncommon,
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
            // Primary hit
            yield return
                new DamageVar(
                    7,
                    ValueProp.Move
                );

            // AoE per plague
            yield return
                new DamageVar(
                    SplashDamageKey,
                    2,
                    ValueProp.Move
                );
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override
        async Task OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        ArgumentNullException
            .ThrowIfNull(
                play.Target
            );

        var target =
            play.Target;

        // -----------------------------
        // PRIMARY HIT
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
        // COUNT TOTAL
        // PLAGUE STACKS
        // -----------------------------
        int plagueStacks =
            target
                .Powers
                .OfType<
                    PlaguePower>()
                .Sum(
                    p =>
                        (int)
                        p.Amount
                );

        if (
            plagueStacks
            <= 0
        )
        {
            return;
        }

        int splashHits =
            plagueStacks;

        // -----------------------------
        // SPLASH DAMAGE
        // -----------------------------
        await DamageCmd
            .Attack(
                this
                    .DynamicVars[
                        SplashDamageKey
                    ]
                    .BaseValue
            )
            .WithHitCount(
                splashHits
            )
            .FromCard(
                this
            )
            .TargetingAllOpponents(
                this
                    .CombatState
            )
            .WithHitFx(
                "vfx/vfx_bloody_impact"
            )
            .Execute(
                ctx
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override
        void OnUpgrade()
    {
        this
            .DynamicVars
            .Damage
            .UpgradeValueBy(
                3
            );

        this
            .DynamicVars[
                SplashDamageKey
            ]
            .UpgradeValueBy(
                4
            );
    }
}