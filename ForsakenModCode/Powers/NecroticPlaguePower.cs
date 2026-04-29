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

        this.SetAmount(this.Amount - 1);

        await CheckForRemoval();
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