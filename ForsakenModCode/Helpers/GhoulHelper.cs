namespace ForsakenMod.ForsakenModCode.Helpers;

using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

public static class GhoulHelper
{
    // -------------------------------------------------
    // READ
    // -------------------------------------------------
    public static int PeekGhoulStacks(Creature creature)
    {
        var power = creature.GetPower<GhoulControllerPower>();
        return (int)(power?.GetGhoulStacks() ?? 0);
    }

    public static bool HasGhoul(Creature creature)
    {
        var power = creature.GetPower<GhoulControllerPower>();
        return power != null && power.GetGhoulStacks() > 0;
    }

    // -------------------------------------------------
    // CONSUME (NO DAMAGE)
    // -------------------------------------------------
    public static async Task<int> ConsumeGhoul(
        PlayerChoiceContext ctx,
        Creature creature)
    {
        var power = creature.GetPower<GhoulControllerPower>();

        if (power == null)
            return 0;

        int value = (int)power.GetGhoulStacks();

        await power.ConsumeWithoutTrigger();

        return value;
    }

    // -------------------------------------------------
    // CONSUME (WITH DAMAGE)
    // -------------------------------------------------
    public static async Task<int> ConsumeGhoulAndTrigger(
        PlayerChoiceContext ctx,
        Creature creature)
    {
        var power = creature.GetPower<GhoulControllerPower>();

        if (power == null)
            return 0;

        int value = (int)power.GetGhoulStacks();

        await power.TriggerWithDamage(ctx);

        return value;
    }
}