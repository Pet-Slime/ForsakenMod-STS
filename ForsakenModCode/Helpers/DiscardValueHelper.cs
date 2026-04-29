using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Linq;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Helpers;

/// <summary>
/// Helper methods for effects that discard cards
/// and use their total cost as a value.
/// 
/// Empower cards will commonly use this.
/// </summary>
public static class DiscardValueHelper
{
    /// <summary>
    /// Returns the discard value of a card.
    ///
    /// Rules:
    /// - X cost cards = 0
    /// - Negative/unplayable costs = 0
    /// - Uses TRUE resolved cost in combat (includes TryModifyEnergyCostInCombat)
    /// </summary>
    public static int GetDiscardValue(CardModel card)
    {
        // X-cost cards contribute 0
        if (card.EnergyCost.CostsX)
            return 0;

        int cost;

        // ✅ If in combat → use TRUE final cost (includes all modifiers)
        if (card.CombatState != null)
        {
            cost = card.EnergyCost.GetResolved();
        }
        else
        {
            // ⚠️ Fallback (preview / non-combat safety)
            cost = card.EnergyCost.GetWithModifiers(CostModifiers.All);
        }

        // Prevent negatives
        return cost < 0 ? 0 : cost;
    }

    /// <summary>
    /// Player may discard UP TO maxCards from hand.
    /// Returns the total summed discard value.
    ///
    /// Example:
    /// maxCards = 2
    /// Player discards a 2-cost and 1-cost card
    /// Returns 3
    /// </summary>
    public static async Task<int> DiscardAndSum(
        PlayerChoiceContext ctx,
        Player owner,
        int maxCards,
        AbstractModel? source = null)
    {
        // Find hand pile
        var hand = owner.Piles.First(p => p.Type == PileType.Hand);

        // No cards in hand = no effect
        if (hand.Cards.Count == 0)
            return 0;

        // Cannot discard more than hand size
        int allowed = maxCards;

        if (allowed > hand.Cards.Count)
            allowed = hand.Cards.Count;

        // Safety check
        if (allowed <= 0)
            return 0;

        // Select 0 to allowed cards
        var selected = await CardSelectCmd.FromHandForDiscard(
            ctx,
            owner,
            new CardSelectorPrefs(
                CardSelectorPrefs.DiscardSelectionPrompt,
                0,          // minimum picks
                allowed),   // maximum picks
            null!,
            source!);

        int total = 0;

        // Sum values, then discard each selected card
        foreach (var card in selected)
        {
            total += GetDiscardValue(card);
            await CardCmd.Discard(ctx, card);
        }

        return total;
    }

    /// <summary>
    /// Player repeatedly discards until total cost
    /// reaches at least minimumTotal.
    ///
    /// Returns final total.
    ///
    /// Example:
    /// Need 4 total
    /// Discard 2, then 1, then 2
    /// Returns 5
    /// </summary>
    public static async Task<int> DiscardUntilTotal(
        PlayerChoiceContext ctx,
        Player owner,
        int minimumTotal,
        AbstractModel? source = null)
    {
        var hand = owner.Piles.First(p => p.Type == PileType.Hand);

        if (hand.Cards.Count == 0)
            return 0;

        int runningTotal = 0;

        while (runningTotal < minimumTotal &&
               hand.Cards.Count > 0)
        {
            // Choose exactly 1 each loop
            var selected = await CardSelectCmd.FromHandForDiscard(
                ctx,
                owner,
                new CardSelectorPrefs(
                    CardSelectorPrefs.DiscardSelectionPrompt,
                    1,
                    1),
                null!,
                source!);

            var card = selected.FirstOrDefault();

            // If cancelled somehow, stop
            if (card == null)
                break;

            runningTotal += GetDiscardValue(card);

            await CardCmd.Discard(ctx, card);
        }

        return runningTotal;
    }
}