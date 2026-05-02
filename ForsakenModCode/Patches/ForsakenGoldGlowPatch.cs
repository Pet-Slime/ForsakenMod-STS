using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Interfaces;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(typeof(CardModel), "ShouldGlowGold", MethodType.Getter)]
public static class ForsakenGoldGlowPatch
{
    [HarmonyPostfix]
    public static void Postfix(CardModel __instance, ref bool __result)
    {
        // Respect existing gold glow
        if (__result)
            return;

        // Only in hand (important for performance + correctness)
        if (__instance.Pile?.Type != PileType.Hand)
            return;

        // Check if card provides gold glow logic
        if (__instance is IGoldGlowProvider provider)
        {
            if (provider.ShouldApplyGoldGlow(__instance))
            {
                __result = true;
            }
        }
    }
}