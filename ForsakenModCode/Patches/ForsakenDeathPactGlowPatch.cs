using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Cards;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(typeof(CardModel), "ShouldGlowGold", MethodType.Getter)]
public static class ForsakenDeathPactGlowPatch
{
    [HarmonyPostfix]
    public static void Postfix(CardModel __instance, ref bool __result)
    {
        // Don't override existing gold
        if (__result)
            return;

        if (__instance is not ForsakenDeathPactCard card)
            return;

        var creature = card.Owner?.Creature;
        if (creature == null)
            return;

        // Only glow in hand (important)
        if (__instance.Pile?.Type != PileType.Hand)
            return;

        if (GhoulHelper.HasGhoul(creature))
        {
            __result = true;
        }
    }
}