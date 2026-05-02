using HarmonyLib;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Cards;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(typeof(CardModel), "ShouldGlowGold", MethodType.Getter)]
public static class ForsakenReapingGlowPatch
{
    [HarmonyPostfix]
    public static void Postfix(CardModel __instance, ref bool __result)
    {
        // Don’t override if already glowing gold
        if (__result)
            return;

        if (__instance is not ForsakenReapingCard card)
            return;

        var owner = card.Owner;
        if (owner == null)
            return;

        // Only care about hand (same as Hermit)
        if (__instance.Pile?.Type != PileType.Hand)
            return;

        var discard = PileType.Discard
            .GetPile(owner)
            .Cards;

        var virulent = discard
            .Where(c => c.Keywords.Contains(ForsakenKeywords.Virulent))
            .ToList();

        if (virulent.Count == 0)
            return;

        int highestCost = virulent.Max(c => c.EnergyCost.GetResolved());

        // GOLD condition
        if (highestCost >= 2)
        {
            __result = true;
        }
    }
}