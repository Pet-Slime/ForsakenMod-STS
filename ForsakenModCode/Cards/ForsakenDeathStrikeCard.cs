using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenDeathStrikeCard
    : ForsakenModCard
{
    private const int
        BaseDamage =
            8;

    private const int
        UpgradeDamage =
            3;

    private const int
        BaseRaise =
            3;

    private const int
        UpgradeRaise =
            2;

    public
        ForsakenDeathStrikeCard()
        : base(
            1,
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
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        if (
            play.Target
            == null
        )
        {
            return;
        }

        // ------------------
        // DAMAGE
        // ------------------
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
                play
                    .Target
            )
            .WithHitFx(
                "vfx/vfx_attack_slash"
            )
            .Execute(
                ctx
            );

// ------------------
// RAISE
// ------------------
        int raiseAmount =
            this
                .DynamicVars[
                    RaiseDynamicVar
                        .Key
                ]
                .IntValue;

        var creature =
            this.Owner
                ?.Creature;

        await RaiseHelper
            .Raise(
                creature,
                ctx,
                raiseAmount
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