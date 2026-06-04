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
            ref RelicModel __result)
    {
        if (
            starterRelic
            is not
            ForsakenPlagueRelic
        )
        {
            return;
        }

        __result =
            ModelDb
                .Relic<
                    ForsakenPlagueRelicUpgraded>()
                .ToMutable();
    }
}