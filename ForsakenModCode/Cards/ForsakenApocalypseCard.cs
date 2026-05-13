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
    ForsakenApocalypseCard
    : ForsakenModCard
{
    private const int
        BaseDamage =
            6;

    private const int
        UpgradeDamage =
            2;

    public
        ForsakenApocalypseCard()
        : base(
            4,
            CardType.Attack,
            CardRarity.Ancient,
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
            if (
                this.IsUpgraded
            )
            {
                yield return
                    CardKeyword
                        .Retain;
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

        if (
            owner == null
        )
        {
            return;
        }

        if (
            play.Target
            == null
        )
        {
            return;
        }

        // -----------------------------
        // RESET TRACKER
        // -----------------------------
        VirulentTrackerHelper
            .Reset();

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
                        != null
                        &&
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
        // -----------------------------
        int triggerCount =
            VirulentTrackerHelper
                .GetTriggers();

        if (
            triggerCount
            <= 0
        )
        {
            return;
        }

        // -----------------------------
        // SINGLE TARGET DAMAGE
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
                play.Target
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