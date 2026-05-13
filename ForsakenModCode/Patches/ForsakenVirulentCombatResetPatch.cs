using HarmonyLib;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Hooks;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch]
public static class
    ForsakenVirulentCombatResetPatch
{
    [HarmonyPatch(
        typeof(Hook),
        nameof(Hook.BeforeCombatStart)
    )]
    [HarmonyPostfix]
    public static void
        Postfix(
            CombatState combatState)
    {
        VirulentTrackerHelper
            .Reset();
    }
}