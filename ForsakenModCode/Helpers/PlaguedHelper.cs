using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Cards;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace ForsakenMod.ForsakenModCode.Helpers;

/// <summary>
/// Central logic for:
/// - Plagued keyword behavior
/// - Plague generation
/// Used by cards, relics, and future systems.
/// </summary>
public static class PlaguedHelper
{
    // -------------------------------------------------
    // KEYWORD HELPERS
    // -------------------------------------------------

    /// <summary>
    /// Adds the Plagued keyword to a card.
    /// </summary>
    public static void Apply(CardModel card)
    {
        if (card == null)
            return;

        card.AddKeyword(ForsakenKeywords.Plagued);
    }

    /// <summary>
    /// Determines if a card should behave as Plagued.
    /// Includes keyword + Unholy Aura interaction.
    /// </summary>
    public static bool IsPlagued(CardModel card)
    {
        if (card == null)
            return false;

        // Explicit keyword
        if (card.Keywords.Contains(ForsakenKeywords.Plagued))
            return true;

        // Aura turns attacks into plagued
        if (HasUnholyAura(card) && card.Type == CardType.Attack)
            return true;

        return false;
    }

    /// <summary>
    /// Checks if the owner has Unholy Aura power.
    /// </summary>
    public static bool HasUnholyAura(CardModel card)
    {
        if (card?.Owner?.Creature == null)
            return false;

        return card.Owner.Creature.Powers
            .Any(p => p is ForsakenUnholyAuraPower);
    }

    // -------------------------------------------------
    // MAIN TRIGGER (USED BY PATCH)
    // -------------------------------------------------

    /// <summary>
    /// Called after a card is played.
    /// If Plagued → generate a plague.
    /// </summary>
    public static async Task TriggerIfPlagued(
        PlayerChoiceContext ctx,
        CardModel source)
    {
        if (source == null)
            return;

        if (!IsPlagued(source))
            return;

        await AddRandomPlagueToHand(source);
    }

    // -------------------------------------------------
    // CARD ENTRY POINT
    // -------------------------------------------------

    /// <summary>
    /// Generates plague from a CARD source.
    /// Uses card upgrade + aura logic.
    /// </summary>
    public static async Task AddRandomPlagueToHand(CardModel source)
    {
        if (source?.Owner == null)
            return;

        bool shouldUpgrade = source.IsUpgraded;

        // Aura can force upgrades
        if (HasUnholyAura(source))
            shouldUpgrade = true;

        await CreateAndAddRandomPlague(
            source.Owner,
            shouldUpgrade);
    }

    // -------------------------------------------------
    // RELIC ENTRY POINT
    // -------------------------------------------------

    /// <summary>
    /// Generates plague from a RELIC source.
    /// Note: No PlayerChoiceContext needed here.
    /// </summary>
    public static async Task AddRandomPlagueToHand(RelicModel source)
    {
        if (source?.Owner == null)
            return;

        bool shouldUpgrade =
            source.Owner.Creature.Powers
            .OfType<ForsakenUnholyAuraPower>()
            .Any(p => p.CreatesUpgradedPlagues);

        await CreateAndAddRandomPlague(
            source.Owner,
            shouldUpgrade);
    }

    // -------------------------------------------------
    // CORE FACTORY (SINGLE SOURCE OF TRUTH)
    // -------------------------------------------------

    /// <summary>
    /// Creates and adds a random Plague card to hand.
    /// This is the ONLY place where plague cards are spawned.
    /// </summary>
    private static async Task CreateAndAddRandomPlague(
        Player owner,
        bool shouldUpgrade)
    {
        // Get all plague cards from token pool
        var options = ModelDb
            .CardPool<TokenCardPool>()
            .AllCards
            .Where(c => c is PlagueCard)
            .ToList();

        if (options.Count == 0)
            return;

        // Use run RNG (important for determinism)
        var selected =
            owner.RunState.Rng.CombatCardSelection
            .NextItem(options);

        if (selected == null)
            return;

        var combat = owner.Creature?.CombatState;
        if (combat == null)
            return;

        // Create a proper combat instance
        var created = combat.CreateCard(
            ModelDb.GetById<CardModel>(selected.Id),
            owner);

        // Apply upgrade if needed
        if (shouldUpgrade && created.IsUpgradable)
        {
            created.UpgradeInternal();
            created.FinalizeUpgradeInternal();
        }

        // Add to hand using correct pipeline (triggers hooks, visuals, etc.)
        await CardPileCmd.AddGeneratedCardToCombat(
            created,
            PileType.Hand,
            true);
    }
}