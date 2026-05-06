using ForsakenMod.ForsakenModCode.Character;
using HarmonyLib;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Patches;

// =====================================================
// AFTER CARD DRAWN (VIRULENT + UI SAFE)
// =====================================================
[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardDrawn))]
public static class ForsakenAfterCardDrawnPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        CombatState? combatState,
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        var player = card.Owner;

        // ------------------
        // VIRULENT AUTO-PLAY
        // ------------------
        if (card.Keywords.Contains(ForsakenKeywords.Virulent))
        {
            GD.Print($"[Virulent] Auto-playing: {card.GetType().Name}");

            // ✅ COUNT THE TRIGGER
            VirulentTrackerHelper.MarkTriggered();

            TaskHelper.RunSafely(AutoPlayAndRefresh(card));
        }
        else
        {
            // ------------------
            // NORMAL DRAW → REFRESH UI
            // ------------------
            ForsakenUIHelper.Refresh(player);
            GhoulUiHelper.Refresh(); // ← FIXED
        }
    }

    // =====================================================
    // VIRULENT AUTO-PLAY FLOW (SAFE)
    // =====================================================
    private static async Task AutoPlayAndRefresh(CardModel card)
    {
        var owner = card.Owner;

        card.ExhaustOnNextPlay = true;

        // ------------------
        // AUTO PLAY
        // ------------------
        await CardCmd.AutoPlay(
            new ThrowingPlayerChoiceContext(),
            card,
            null
        );

        // ------------------
        // REPLACEMENT DRAW
        // ------------------
        await CardPileCmd.Draw(
            new ThrowingPlayerChoiceContext(),
            1,
            owner
        );

        // ------------------
        // FINAL UI REFRESH
        // ------------------
        ForsakenUIHelper.Refresh(owner);
        GhoulUiHelper.Refresh(); // ← FIXED
    }
}