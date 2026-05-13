using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenTheBlightCard
    : ForsakenModCard
{
    private const int
        BaseDamage =
            4;

    private const int
        UpgradeDamage =
            2;

    public
        ForsakenTheBlightCard
        ()
        : base(
            4,
            CardType.Attack,
            CardRarity.Rare,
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
            yield return CardKeyword.Exhaust;
            if (
                this.IsUpgraded
            )
            {
                yield return CardKeyword.Retain;
            }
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
        var owner =
            this.Owner;

        var target =
            play.Target;

        if (
            owner == null
            || target == null
        )
        {
            return;
        }

        // -----------------------------
        // FIND VIRULENT IN EXHAUST
        // -----------------------------
        var virulentCards =
            PileType
                .Exhaust
                .GetPile(
                    owner
                )
                .Cards
                .Where(
                    c =>
                        c.Keywords
                            .Contains(
                                ForsakenKeywords
                                    .Virulent
                            )
                )
                .ToList();

        // -----------------------------
        // PLAY ALL VIRULENT
        // -----------------------------
        foreach (
            var card
            in virulentCards
        )
        {
            await CardCmd
                .AutoPlay(
                    ctx,
                    card,
                    null
                );
        }

        // -----------------------------
        // VIRULENT COUNT
        // THIS COMBAT
        // -----------------------------
        int triggerCount =
            VirulentTrackerHelper
                .GetTriggers();

        // safety cap
        triggerCount =
            System.Math
                .Min(
                    triggerCount,
                    99
                );

        if (
            triggerCount
            <= 0
        )
        {
            return;
        }

        // -----------------------------
        // TARGET MAY HAVE
        // DIED DURING
        // VIRULENT CHAIN
        // -----------------------------
        if (
            !target
                .IsAlive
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
            .WithHitCount(
                triggerCount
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
                UpgradeDamage
            );
    }
}