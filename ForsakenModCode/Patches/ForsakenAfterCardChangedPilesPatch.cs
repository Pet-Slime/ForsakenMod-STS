using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Runs;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// AFTER CARD CHANGED PILES (REAL HOOK)
// =====================================================
[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardChangedPiles))]
public static class ForsakenAfterCardChangedPilesPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        IRunState runState,
        CombatState combatState,
        CardModel card,
        PileType oldPile,
        AbstractModel source)
    {
        if (card == null)
            return;

        var player = card.Owner;
        if (player == null)
            return;

        // ------------------
        // CHECK CURRENT PILE (NOT PARAMS)
        // ------------------
        var currentPile = card.Pile;

        if (currentPile != null && currentPile.Type == PileType.Discard)
        {
            ForsakenUIHelper.Refresh(player);
        }
    }
}