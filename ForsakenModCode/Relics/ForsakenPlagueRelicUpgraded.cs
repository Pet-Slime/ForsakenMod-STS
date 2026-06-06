using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Relics;

public class ForsakenPlagueRelicUpgraded
    : ForsakenModRelic
{
    public override RelicRarity Rarity
        => RelicRarity.Starter;

    // -------------------------------------------------
    // TURN START
    // -------------------------------------------------
    public override async Task
        AfterSideTurnStart(
            CombatSide side,
            IReadOnlyList<Creature> participants,
            ICombatState combatState)
    {
        if (
            this.Owner?.Creature
            == null
        )
        {
            return;
        }

        if (
            !participants.Contains(
                this.Owner
                    .Creature
            )
        )
        {
            return;
        }

        await DoEffect();
    }

    // -------------------------------------------------
    // EFFECT
    // -------------------------------------------------
    private async Task
        DoEffect()
    {
        var owner =
            Owner;

        if (
            owner == null
        )
        {
            return;
        }

        var runState =
            owner.RunState;

        var plagues =
            PlagueRegistry
                .GetAllPlagues()
                .ToList();

        if (
            plagues.Count == 0
        )
        {
            return;
        }

        var template =
            runState
                .Rng
                .CombatTargets
                .NextItem(
                    plagues
                );

        if (
            template == null
        )
        {
            return;
        }

        // ------------------
        // CREATE CARD
        // ------------------
        var drawPile =
            PileType
                .Draw
                .GetPile(
                    owner
                );

        var discardPile =
            PileType
                .Discard
                .GetPile(
                    owner
                );

        var sourceCard =
            drawPile
                .Cards
                .FirstOrDefault()

            ??

            discardPile
                .Cards
                .FirstOrDefault();

        if (
            sourceCard
                ?.CardScope
            == null
        )
        {
            return;
        }

        var newCard =
            sourceCard
                .CardScope
                .CreateCard(
                    template,
                    owner
                );

        Flash();

        await CardPileCmd
            .AddGeneratedCardToCombat(
                newCard,
                PileType.Hand,
                owner
            );
    }
}