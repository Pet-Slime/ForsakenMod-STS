using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Helpers;
using Godot;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Patches;

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardPlayed))]
public static class ForsakenAfterCardPlayedPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        CombatState combatState,
        PlayerChoiceContext ctx,
        CardPlay cardPlay)
    {
        var card = cardPlay?.Card;
        if (card == null)
            return;

        GD.Print($"[Forsaken] Played: {card.GetType().Name}");

        var player = card.Owner;
        var creature = player?.Creature;

        // ------------------
        // PLAGUED
        // ------------------
        bool hasPlagued =
            card.Keywords != null &&
            card.Keywords.Contains(ForsakenKeywords.Plagued);

        bool hasAuraPlagued =
            creature?.GetPower<ForsakenUnholyAuraPower>() != null &&
            card.Type == CardType.Attack;

        if (hasPlagued || hasAuraPlagued)
        {
            TaskHelper.RunSafely(
                PlaguedHelper.TriggerIfPlagued(ctx, card)
            );
        }

        // ------------------
        // UI REFRESH
        // ------------------
        if (player != null)
        {
            ForsakenUIHelper.Refresh(player);
        }
    }
}