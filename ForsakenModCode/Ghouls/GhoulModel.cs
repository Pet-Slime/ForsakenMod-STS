using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Runs;
using System;

namespace ForsakenMod.ForsakenModCode.Ghouls;

public class GhoulModel
{
    public Guid Id { get; } = Guid.NewGuid();

    public int Stacks { get; private set; }

    public GhoulModel(int stacks)
    {
        Stacks = stacks;
    }

    // -------------------------------------------------
    // TURN END (MAIN EFFECT)
    // -------------------------------------------------
    public virtual async Task OnBeforeTurnEnd(
        PlayerChoiceContext ctx,
        Creature owner)
    {
        var combat = owner?.CombatState;
        if (combat == null)
            return;

        var enemies = combat
            .GetOpponentsOf(owner)
            .Where(e => e.IsHittable)
            .ToList();

        if (enemies.Count == 0)
            return;

        var runState = combat.RunState;
        if (runState == null)
            return;

        var target = runState.Rng.CombatTargets.NextItem(enemies);

        if (target == null || !target.IsAlive)
            return;

        await CreatureCmd.Damage(
            ctx,
            target,
            Stacks,
            ValueProp.Unblockable | ValueProp.Unpowered,
            null,
            null
        );
    }

    // -------------------------------------------------
    // TURN START (unused)
    // -------------------------------------------------
    public virtual async Task OnAfterTurnStart(
        PlayerChoiceContext ctx,
        Creature owner)
    {
        await Task.CompletedTask;
    }

    public void AddStacks(int amount)
    {
        if (amount <= 0)
            return;

        Stacks += amount;
    }
}