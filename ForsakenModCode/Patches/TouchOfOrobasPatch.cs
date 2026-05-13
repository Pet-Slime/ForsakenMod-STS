using HarmonyLib;

using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

using ForsakenMod.ForsakenModCode.Relics;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(
    typeof(TouchOfOrobas),
    nameof(
        TouchOfOrobas
            .GetUpgradedStarterRelic
    )
)]
public static class
    ForsakenOrobasPatch
{
    [HarmonyPrefix]
    public static bool
        Prefix(
            RelicModel starterRelic,
            ref RelicModel
                __result)
    {
        // ------------------
        // FORSAKEN RELIC
        // ------------------
        if (
            starterRelic
            is ForsakenPlagueRelic
        )
        {
            __result =
                ModelDb
                    .Relic<
                        ForsakenPlagueRelicUpgraded>()
                    .ToMutable();

            return false;
        }

        // ------------------
        // VANILLA
        // ------------------
        return true;
    }
}