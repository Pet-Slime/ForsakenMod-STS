using System.Collections.Generic;
using System.Threading.Tasks;

using BaseLib.Abstracts;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Ghouls;
using MegaCrit.Sts2.Core.Rooms;

namespace ForsakenMod.ForsakenModCode.Models;

public sealed class GhoulCombatModel
    : CustomSingletonModel
{
    public GhoulCombatModel()
        : base(
            receiveCombatHooks: true,
            receiveRunHooks: false)
    {
    }

    // -------------------------------------------------
    // AFTER PLAYER TURN ENDS
    // GHOULS ATTACK
    // -------------------------------------------------
    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext ctx,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (
            side
            != CombatSide.Player
        )
        {
            return;
        }

        foreach (
            var creature
            in participants
        )
        {
            var queue =
                GhoulComponent
                    .Get(
                        creature
                    );

            if (
                queue
                == null
            )
            {
                continue;
            }

            await queue
                .BeforeTurnEnd(
                    ctx
                );
        }
    }
    // -------------------------------------------------
// COMBAT END
// RESET GHOULS
// -------------------------------------------------
    public override Task AfterCombatEnd(
        CombatRoom room)
    {
        foreach (
            var player
            in room
                .CombatState
                .Players
        )
        {
            var creature =
                player
                    ?.Creature;

            if (
                creature
                == null
            )
            {
                continue;
            }

            var queue =
                GhoulComponent
                    .Get(
                        creature
                    );

            queue
                ?.ResetForCombatEnd();
        }

        return Task
            .CompletedTask;
    }
}