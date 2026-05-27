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
    [HarmonyPostfix]
    public static void
        Postfix(
            RelicModel starterRelic,
            ref RelicModel result)
    {
        // ------------------
        // FORSAKEN RELIC
        // ------------------
        if (
            starterRelic
            is not
            ForsakenPlagueRelic
        )
        {
            return;
        }

        result =
            ModelDb
                .Relic<
                    ForsakenPlagueRelicUpgraded>()
                .ToMutable();
    }
}