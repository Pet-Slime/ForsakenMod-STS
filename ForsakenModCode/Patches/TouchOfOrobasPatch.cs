using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using ForsakenMod.ForsakenModCode.Relics;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(typeof(TouchOfOrobas), "GetUpgradedStarterRelic")]
public static class ForsakenOrobasPatch
{
    [HarmonyPrefix]
    public static bool Prefix(
        RelicModel starterRelic,
        ref RelicModel __result)
    {
        // ------------------
        // OUR RELIC
        // ------------------
        if (starterRelic is ForsakenPlagueRelic)
        {
            __result = ModelDb.Relic<ForsakenPlagueRelicUpgraded>();
            return false;
        }

        // ------------------
        // DEFAULT BEHAVIOR
        // ------------------
        return true;
    }
}