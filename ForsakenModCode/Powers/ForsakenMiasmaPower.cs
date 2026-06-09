using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenMiasmaPower
    : ForsakenModPower
{
    // -------------------------------------------------
    // POWER TYPE
    // -------------------------------------------------
    public override PowerType
        Type
        => PowerType.Buff;

    public override PowerStackType
        StackType
        => PowerStackType.Counter;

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
            !participants.Contains(
                this.Owner
            )
        )
        {
            return;
        }

        var player =
            this.Owner.Player;

        if (
            player == null
        )
        {
            return;
        }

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

        this.Flash();

        // ------------------
        // GENERATE PLAGUES
        // EQUAL TO POWER AMOUNT
        // ------------------
        for (
            int i = 0;
            i < this.Amount;
            i++
        )
        {
            var template =
                combatState
                    .RunState
                    .Rng
                    .CombatCardGeneration
                    .NextItem(
                        plagues
                    );

            if (
                template == null
            )
            {
                continue;
            }

            var drawPile =
                PileType
                    .Draw
                    .GetPile(
                        player
                    );

            var discardPile =
                PileType
                    .Discard
                    .GetPile(
                        player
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
                continue;
            }

            var newCard =
                sourceCard
                    .CardScope
                    .CreateCard(
                        template,
                        player
                    );

            await CardPileCmd
                .AddGeneratedCardToCombat(
                    newCard,
                    PileType.Hand,
                    player
                );
        }
    }
}