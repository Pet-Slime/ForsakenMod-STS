using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Commands;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// COMBAT START SETUP
// =====================================================
[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCombatStart))]
public static class ForsakenCombatStartPatch
{
    [HarmonyPostfix]
    public static void Postfix(CombatState combatState)
    {
        var player = LocalContext.GetMe(combatState);
        if (player == null)
            return;

        var creature = player.Creature;



        // ------------------
        // RESET GHOUL QUEUE
        // ------------------
        var queue = GhoulComponent.GetOrCreate(creature);
        queue.Clear();
    }
}