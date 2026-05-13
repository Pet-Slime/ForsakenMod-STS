using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenClawingShadowsCard
    : ForsakenModCard
{
    private const int
        BaseCost =
            4;

    private const int
        BaseDamage =
            18;

    private const int
        UpgradeDamage =
            4;

    public
        ForsakenClawingShadowsCard()
        : base(
            BaseCost,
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
            yield return
                new DamageVar(
                    BaseDamage,
                    ValueProp.Move
                );
        }
    }

    // -------------------------------------------------
    // COST MODIFICATION
    // Reduce by cards discarded
    // this turn
    // -------------------------------------------------
    public override bool
        TryModifyEnergyCostInCombat(
            CardModel card,
            decimal currentCost,
            out decimal modifiedCost)
    {
        modifiedCost =
            currentCost;

        if (
            card != this
        )
        {
            return false;
        }

        int discardedThisTurn =
            CombatManager
                .Instance
                .History
                .Entries
                .OfType<
                    CardDiscardedEntry>()
                .Count(
                    e =>
                        e
                            .HappenedThisTurn(
                                this.CombatState
                            )
                        &&
                        e.Card
                            .Owner
                        ==
                        this.Owner
                );

        decimal newCost =
            currentCost
            - discardedThisTurn;

        if (
            newCost < 0
        )
        {
            newCost = 0;
        }

        modifiedCost =
            newCost;

        return true;
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override
        async Task OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        if (
            play.Target
            is not
            {
                IsAlive: true
            }
        )
        {
            return;
        }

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