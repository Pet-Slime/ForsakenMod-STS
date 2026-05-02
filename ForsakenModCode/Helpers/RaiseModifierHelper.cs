using MegaCrit.Sts2.Core.Entities.Creatures;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class RaiseModifierHelper
{
    /// <summary>
    /// Applies all Raise modifiers (powers, relics later, etc.)
    /// </summary>
    public static int ModifyRaise(Creature creature, int baseAmount)
    {
        int result = baseAmount;

        foreach (var power in creature.Powers)
        {
            if (power is RaiseBoostPower boost)
            {
                result += boost.Amount;
            }
        }

        return result;
    }
}