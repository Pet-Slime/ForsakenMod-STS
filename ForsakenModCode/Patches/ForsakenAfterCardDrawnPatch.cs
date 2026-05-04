using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using HarmonyLib;
using Godot;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// AFTER CARD DRAWN (VIRULENT + TRACKER + UI)
// =====================================================
[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardDrawn))]
public static class ForsakenAfterCardDrawnPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        CombatState combatState,
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        if (card == null)
            return;

        var player = card.Owner;

        // ------------------
        // RESET TRACKER
        // ------------------
        VirulentTrackerHelper.Reset();

        // ------------------
        // VIRULENT AUTO-PLAY (FIXED)
        // ------------------
        if (card.Keywords.Contains(ForsakenKeywords.Virulent))
        {
            GD.Print($"[Virulent] Auto-playing: {card.GetType().Name}");

            // Mark BEFORE autoplay so power sees it
            VirulentTrackerHelper.MarkTriggered();

            TaskHelper.RunSafely(AutoPlayAndRefresh(card));
        }

        // ------------------
        // UI UPDATE (SAFE)
        // ------------------
        if (player != null)
        {
            ForsakenUIHelper.Refresh(player);
            GhoulUiHelper.Refresh(player);
        }
    }

    // =====================================================
    // VIRULENT AUTO-PLAY LOGIC
    // =====================================================
    private static async Task AutoPlayAndRefresh(CardModel card)
    {
        var owner = card.Owner;

        // Ensure exhaust behavior
        card.ExhaustOnNextPlay = true;

        await CardCmd.AutoPlay(
            new ThrowingPlayerChoiceContext(),
            card,
            null
        );

        // Draw replacement (Virulent rule)
        await CardPileCmd.Draw(
            new ThrowingPlayerChoiceContext(),
            1,
            owner
        );

        // FINAL refresh AFTER state changes
        if (owner != null)
        {
            ForsakenUIHelper.Refresh(owner);
        }
    }
}