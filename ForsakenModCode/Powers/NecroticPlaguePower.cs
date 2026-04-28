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
        if (dealer != this.Owner)
            return;

        if (!props.IsPoweredAttack())
            return;

        int damage = this.Amount;
        if (damage <= 0)
            return;

        this.Flash();

        await CreatureCmd.Damage(
            choiceContext,
            this.Owner,
            damage,
            ValueProp.Unpowered,
            this.Owner,
            null);

        // Reduce stack
        this.SetAmount(this.Amount - 1);

        // ✅ FIX
        await CheckForRemoval();
    }

    public override async Task AfterTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side)
    {
        if (this.Owner.Side == side && this.Amount > 0)
        {
            this.SetAmount(this.Amount - 1);

            // ✅ FIX
            await CheckForRemoval();
        }
    }

    // -------------------------------------------------
    // CENTRALIZED CLEANUP
    // -------------------------------------------------
    private async Task CheckForRemoval()
    {
        if (this.Amount <= 0)
        {
            await PowerCmd.Remove(this);
        }
    }
}