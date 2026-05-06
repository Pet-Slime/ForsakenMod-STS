using MegaCrit.Sts2.Core.Entities.Creatures;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class RaiseHelper
{
    // -------------------------------------------------
    // ENTRY POINT
    // -------------------------------------------------
    public static int GetModifiedRaise(Creature creature, int baseValue)
    {
        if (creature == null)
            return baseValue;

        int value = baseValue;

        var aura = creature.GetPower<ForsakenDeathAuraPower>();
        if (aura != null)
        {
            value += (int)aura.Amount;
        }

        return value < 0 ? 0 : value;
    }
}