using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class RaiseHelper
{
    public static async Task ApplyRaise(
        PlayerChoiceContext ctx,
        Creature owner,
        int amount)
    {
        if (owner == null)
            return;

        // -----------------------------------------
        // Ensure controller exists
        // -----------------------------------------
        if (!owner.HasPower<GhoulControllerPower>())
        {
            await PowerCmd.Apply<GhoulControllerPower>(
                owner,
                1,
                owner,
                null
            );
        }

        var ghoulPower = owner.GetPower<GhoulControllerPower>()!;
        
        // -----------------------------------------
        // Perform Raise (this handles replacing ghoul, visuals, etc.)
        // -----------------------------------------
        await ghoulPower.ChannelGhoul(
            new GhoulInstance
            {
                Stacks = amount
            },
            ctx
        );

        // -----------------------------------------
        // Trigger "on Raise" powers
        // -----------------------------------------
        var energyPower = owner.GetPower<RaiseEnergyPower>();
        if (energyPower != null)
        {
            await energyPower.OnRaise(ctx);
        }
    }
}