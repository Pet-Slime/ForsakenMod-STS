using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Helpers;
using Godot;

using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardPlayed))]
public static class ForsakenAfterCardPlayedPatch
{
    [HarmonyPostfix]
    public static async Task Postfix(
        CombatState combatState,
        PlayerChoiceContext ctx,
        CardPlay cardPlay)
    {
        if (cardPlay?.Card == null)
            return;

        var card = cardPlay.Card;
        var player = card.Owner;
        var creature = player?.Creature;

        GD.Print($"[Patch] Played: {card.GetType().Name}");

        if (creature == null)
            return;

        // ------------------
        // BASE PLAGUED
        // ------------------
        if (card.Keywords != null &&
            card.Keywords.Contains(ForsakenKeywords.Plagued))
        {
            await PlaguedHelper.TriggerIfPlagued(ctx, card);
        }


        // ------------------
        // UI
        // ------------------
        if (player != null)
        {
            ForsakenUIHelper.Refresh(player);
        }
    }
}