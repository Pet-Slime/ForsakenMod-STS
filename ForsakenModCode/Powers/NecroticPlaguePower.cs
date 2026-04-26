using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class NecroticPlaguePower : PlaguePower
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult results,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        // Only when afflicted owner attacks
        if (dealer != this.Owner)
            return;

        // Only attack damage
        if (!props.IsPoweredAttack())
            return;

        int damage = this.Amount;
        if (damage <= 0)
            return;

        this.Flash();

        // Owner damages itself
        await CreatureCmd.Damage(
            choiceContext,
            this.Owner,
            damage,
            ValueProp.Unpowered,
            this.Owner,
            null);

        // Lose 1 stack
        this.SetAmount(this.Amount - 1);
    }

    public override Task AfterTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side)
    {
        // Only decay on owner's side turn end
        if (this.Owner.Side == side && this.Amount > 0)
            this.SetAmount(this.Amount - 1);

        return Task.CompletedTask;
    }
}