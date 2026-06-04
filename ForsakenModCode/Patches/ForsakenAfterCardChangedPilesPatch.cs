using HarmonyLib;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// AFTER CARD CHANGED PILES (REAL HOOK)
// =====================================================
[HarmonyPatch(
    typeof(Hook),
    nameof(Hook.AfterCardChangedPiles)
)]
public static class
    ForsakenAfterCardChangedPilesPatch
{
    [HarmonyPostfix]
    public static void
        Postfix(
            IRunState runState,
            ICombatState combatState,
            CardModel card,
            PileType oldPile,
            AbstractModel? clonedBy)
    {
        ForsakenUIHelper
            .Refresh(
                card.Owner
            );
    }
}