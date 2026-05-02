using Godot;

namespace ForsakenMod.ForsakenModCode.Helpers;

using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using ForsakenMod.ForsakenModCode.Powers;

public static class RaiseHelper
{
    /// <summary>
    /// Applies Raise by spawning a Ghoul in a race-safe way.
    /// Always ensures a clean controller state before channeling.
    /// </summary>
    public static async Task ApplyRaise(
        PlayerChoiceContext ctx,
        Creature creature,
        int amount)
    {
        GD.Print($"[Forsaken] ApplyRaise START: {amount}");

        if (amount <= 0)
            return;

        var player = creature.Player;
        if (player == null)
            return;

        // ----------------------------------
        // Create ghoul payload
        // ----------------------------------
        int finalAmount = RaiseModifierHelper.ModifyRaise(creature, amount);

        var ghoul = new GhoulInstance
        {
            Stacks = finalAmount
        };

        // ----------------------------------
        // Get existing controller
        // ----------------------------------
        var power = creature.GetPower<GhoulControllerPower>();

        // ----------------------------------
        // If a valid ghoul exists → replace it
        // (Channel handles proper death + corpse pile)
        // ----------------------------------
        if (power != null && power.GetGhoulStacks() > 0)
        {
            GD.Print("[Forsaken] Replacing existing ghoul");

            await power.ChannelGhoul(ghoul, ctx);
            return;
        }

        // ----------------------------------
        // Otherwise ensure no stale controller remains
        // ----------------------------------
        if (power != null)
        {
            GD.Print("[Forsaken] Removing stale GhoulControllerPower");

            await PowerCmd.Remove<GhoulControllerPower>(creature);
        }

        // ----------------------------------
        // Create fresh controller
        // ----------------------------------
        GD.Print("[Forsaken] Creating new GhoulControllerPower");

        var newPower = await PowerCmd.Apply<GhoulControllerPower>(
            creature,
            amount,
            creature,
            null
        );

        if (newPower == null)
        {
            GD.PrintErr("[Forsaken] Failed to apply GhoulControllerPower");
            return;
        }

        // ----------------------------------
        // Channel ghoul
        // ----------------------------------
        await newPower.ChannelGhoul(ghoul, ctx);
    }
}