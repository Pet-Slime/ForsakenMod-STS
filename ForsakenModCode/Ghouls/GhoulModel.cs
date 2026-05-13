using System;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Ghouls;

public class GhoulModel
{
    public Guid Id
    {
        get;
    }
    =
        Guid.NewGuid();

    public int Stacks
    {
        get;
        private set;
    }

    public GhoulModel(
        int stacks)
    {
        Stacks =
            stacks;
    }

    // -------------------------------------------------
    // ADD STACKS
    // -------------------------------------------------
    public void AddStacks(
        int amount)
    {
        if (
            amount <= 0
        )
        {
            return;
        }

        Stacks +=
            amount;
    }

    // -------------------------------------------------
    // TURN END
    // -------------------------------------------------
    public virtual async Task
        OnBeforeTurnEnd(
            PlayerChoiceContext ctx,
            Creature owner)
    {
        var combat =
            owner
                ?.CombatState;

        if (
            combat == null
        )
        {
            return;
        }

        // -----------------------------
        // FIND VALID ENEMIES
        // -----------------------------
        var enemies =
            combat
                .GetOpponentsOf(
                    owner
                )
                .Where(
                    e =>
                        e
                            .IsHittable
                )
                .ToList();

        if (
            enemies.Count
            == 0
        )
        {
            return;
        }

        var runState =
            combat
                .RunState;

        if (
            runState == null
        )
        {
            return;
        }

        // -----------------------------
        // RANDOM TARGET
        // -----------------------------
        var target =
            runState
                .Rng
                .CombatTargets
                .NextItem(
                    enemies
                );

        if (
            target
            is not
            {
                IsAlive: true
            }
        )
        {
            return;
        }

        // -----------------------------
        // DAMAGE
        // POISON-STYLE
        // -----------------------------
        await CreatureCmd
            .Damage(
                ctx,
                target,
                Stacks,
                ValueProp
                    .Unblockable
                |
                ValueProp
                    .Unpowered,
                null,
                null
            );

        // -----------------------------
        // IF COMBAT ENDED,
        // LET ENGINE SETTLE
        // -----------------------------
        if (
            owner
                .CombatState
            == null
        )
        {
            await Cmd
                .CustomScaledWait(
                    0.10f,
                    0.25f
                );
        }
    }
}