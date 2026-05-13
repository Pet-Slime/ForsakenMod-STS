using HarmonyLib;

using MegaCrit.Sts2.Core.Combat;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(
    typeof(
        CombatState
    ),
    MethodType
        .Constructor
)]
public static class
    ForsakenVirulentCombatResetPatch
{
    [HarmonyPostfix]
    public static void
        Postfix()
    {
        VirulentTrackerHelper
            .Reset();
    }
}