using System;

using BaseLib.Hooks;

using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace ForsakenMod.ForsakenModCode.Powers;


public sealed class ForsakenBloodWellPower
    : ForsakenModPower,
        IHealAmountModifier
{
    // -------------------------------------------------
    // POWER TYPE
    // -------------------------------------------------
    public override PowerType Type
        => PowerType.Buff;

    public override PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // HEAL MODIFIER
    // -------------------------------------------------
    public decimal ModifyHealAdditive(
        Creature creature,
        decimal amount)
    {
        // only affect owner healing
        if (creature != this.Owner)
            return 0M;

        return this.Amount;
    }

    public decimal ModifyHealMultiplicative(
        Creature creature,
        decimal amount)
    {
        return 1M;
    }
}