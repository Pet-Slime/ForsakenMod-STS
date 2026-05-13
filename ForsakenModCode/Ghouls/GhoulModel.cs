using System;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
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

    public GhoulMode Mode
    {
        get;
        private set;
    }
    =
        GhoulMode
            .Normal;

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
    // MODE
    // -------------------------------------------------
    public bool
        IsPoisoned
        =>
            Mode
            ==
            GhoulMode
                .Poisoned;

    public bool
        IsPlagued
        =>
            Mode
            ==
            GhoulMode
                .Plagued;

    public void
        SetMode(
            GhoulMode mode)
    {
        Mode =
            mode;
    }

    // -------------------------------------------------
    // ATTACK TARGET
    // Used by Dark Command
    // -------------------------------------------------
    public virtual async Task
        AttackTarget(
            PlayerChoiceContext ctx,
            Creature target)
    {
        if (
            target is not
            {
                IsAlive: true
            }
        )
        {
            return;
        }

        // -----------------------------
        // POISON MODE
        // -----------------------------
        if (
            IsPoisoned
        )
        {
            await PowerCmd
                .Apply<
                    PoisonPower>(
                    target,
                    Stacks,
                    null,
                    null
                );

            return;
        }

        // -----------------------------
        // NORMAL DAMAGE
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
                        e.IsHittable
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
            target is not
            {
                IsAlive: true
            }
        )
        {
            return;
        }

        // -----------------------------
        // ATTACK
        // -----------------------------
        await AttackTarget(
            ctx,
            target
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