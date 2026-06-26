using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenDanceMacabreCard
    : ForsakenModCard
{
    private const int
        BaseDamage =
            10;

    private const int
        BaseEmpower =
            1;

    private const int
        UpgradeEmpower =
            1;

    public
        ForsakenDanceMacabreCard()
        : base(
            2,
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
        is not
        {
            IsAlive: true
        } target
    )
    {
        return;
    }

    var owner =
        this.Owner;

    if (
        owner == null
    )
    {
        return;
    }

    // ------------------
    // EMPOWER
    // ------------------
    var discarded =
        await DiscardValueHelper
            .DiscardCards(
                ctx,
                owner,
                this
                    .DynamicVars[
                        "Empower"
                    ]
                    .IntValue,
                this
            );

    // ------------------
    // EMPOWER BONUS
    // ------------------
    int empowerBonus =
        discarded
            .Sum(
                DiscardValueHelper
                    .GetDiscardValue
            );

    decimal totalDamage =
        this
            .DynamicVars
            .Damage
            .BaseValue
        +
        empowerBonus;

    // ------------------
    // DAMAGE
    // ------------------
    await DamageCmd
        .Attack(
            totalDamage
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
    // PLAY STRIKES
    // ------------------
    foreach (
        var card
        in discarded
    )
    {
        bool isStrike =
            card
                .Tags
                .Contains(
                    CardTag
                        .Strike
                );

        if (
            !isStrike
        )
        {
            continue;
        }

        Creature? replayTarget =
            target
                .IsAlive
                ? target
                : this
                    .CombatState
                    ?.HittableEnemies
                    .Where(
                        e =>
                            e.IsAlive
                    )
                    .OrderBy(
                        _ =>
                            this
                                .CombatState
                                ?.RunState
                                .Rng
                                .CombatTargets
                                .NextInt()
                    )
                    .FirstOrDefault();

        if (
            replayTarget == null
        )
        {
            continue;
        }

        await CardCmd
            .AutoPlay(
                ctx,
                card,
                replayTarget
            );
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