using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Powers;
using Godot;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class PlaguedHelper
{
    public static async Task TriggerIfPlagued(
        PlayerChoiceContext ctx,
        CardModel card)
    {
        var owner = card.Owner;
        var creature = owner?.Creature;
        var runState = creature?.CombatState?.RunState;

        if (owner == null || creature == null || runState == null)
            return;

        var plagues = PlagueRegistry.GetAllPlagues().ToList();
        if (plagues.Count == 0)
            return;

        var template = runState.Rng.CombatTargets.NextItem(plagues);
        if (template == null)
            return;

        // ------------------
        // GET VALID CARD SCOPE (NOT FROM PLAYED CARD)
        // ------------------
        var drawPile = PileType.Draw.GetPile(owner);
        var discardPile = PileType.Discard.GetPile(owner);

        var sourceCard =
            drawPile.Cards.FirstOrDefault()
            ?? discardPile.Cards.FirstOrDefault();

        if (sourceCard?.CardScope == null)
        {
            GD.Print("[Plagued] No valid CardScope source");
            return;
        }

        var newCard = sourceCard.CardScope.CreateCard(template, owner);

        GD.Print("[Plagued] Trigger fired");

        // ------------------
        // UPGRADE LOGIC
        // ------------------
        bool shouldUpgrade = false;

        if (card.IsUpgraded)
            shouldUpgrade = true;

        var aura = creature.GetPower<ForsakenUnholyAuraPower>();
        if (aura != null && aura.ShouldUpgradeGeneratedPlagues())
            shouldUpgrade = true;

        if (shouldUpgrade)
        {
            CardCmd.Upgrade(newCard);
        }

        // ------------------
        // ADD TO HAND
        // ------------------
        await CardPileCmd
            .AddGeneratedCardToCombat(
                newCard,
                PileType.Hand,
                true
            );

        GD.Print($"[Plagued] Source upgraded: {card.IsUpgraded}");
        GD.Print($"[Plagued] Created: {newCard.GetType().Name} (Upgraded: {newCard.IsUpgraded})");
    }

    public static CardModel? CreateRandomPlague(
        CardModel source,
        PileType destination,
        bool autoAdd = true)
    {
        var owner = source.Owner;
        var creature = owner?.Creature;
        var runState = creature?.CombatState?.RunState;

        if (owner == null || creature == null || runState == null)
            return null;

        var plagues = PlagueRegistry.GetAllPlagues().ToList();
        if (plagues.Count == 0)
            return null;

        var template = runState.Rng.CombatTargets.NextItem(plagues);
        if (template == null)
            return null;

        // ------------------
        // GET VALID CARD SCOPE
        // ------------------
        var drawPile = PileType.Draw.GetPile(owner);
        var discardPile = PileType.Discard.GetPile(owner);

        var sourceCard =
            drawPile.Cards.FirstOrDefault()
            ?? discardPile.Cards.FirstOrDefault();

        if (sourceCard?.CardScope == null)
            return null;

        var newCard = sourceCard.CardScope.CreateCard(template, owner);

        // ------------------
        // UPGRADE LOGIC
        // ------------------
        bool shouldUpgrade = source.IsUpgraded;

        var aura = creature.GetPower<ForsakenUnholyAuraPower>();
        if (aura != null && aura.ShouldUpgradeGeneratedPlagues())
            shouldUpgrade = true;

        if (shouldUpgrade)
        {
            CardCmd.Upgrade(newCard);
        }

        // ------------------
        // OPTIONAL AUTO ADD
        // ------------------
        if (autoAdd)
        {
            var pile = destination.GetPile(owner);
            CardPileCmd.Add(newCard, pile);
        }

        return newCard;
    }
    
    public static async Task<CardPileAddResult?>
    CreateRandomPlagueWithPreview(
        CardModel source,
        PileType destination)
{
    var owner =
        source.Owner;

    var creature =
        owner?.Creature;

    var runState =
        creature
            ?.CombatState
            ?.RunState;

    if (
        owner == null
        || creature == null
        || runState == null
    )
    {
        return null;
    }

    var plagues =
        PlagueRegistry
            .GetAllPlagues()
            .ToList();

    if (
        plagues.Count
        == 0
    )
    {
        return null;
    }

    var template =
        runState
            .Rng
            .CombatTargets
            .NextItem(
                plagues
            );

    if (
        template == null
    )
    {
        return null;
    }

    var drawPile =
        PileType
            .Draw
            .GetPile(
                owner
            );

    var discardPile =
        PileType
            .Discard
            .GetPile(
                owner
            );

    var sourceCard =
        drawPile
            .Cards
            .FirstOrDefault()

        ??

        discardPile
            .Cards
            .FirstOrDefault();

    if (
        sourceCard
            ?.CardScope
        == null
    )
    {
        return null;
    }

    var newCard =
        sourceCard
            .CardScope
            .CreateCard(
                template,
                owner
            );

    bool shouldUpgrade =
        source
            .IsUpgraded;

    var aura =
        creature
            .GetPower<
                ForsakenUnholyAuraPower>();

    if (
        aura != null
        &&
        aura
            .ShouldUpgradeGeneratedPlagues()
    )
    {
        shouldUpgrade =
            true;
    }

    if (
        shouldUpgrade
    )
    {
        CardCmd
            .Upgrade(
                newCard
            );
    }

    return await CardPileCmd
        .AddGeneratedCardToCombat(
            newCard,
            destination,
            true
        );
}
    public static bool HasKeyword(CardModel card, CardKeyword keyword)
    {
        if (card.Keywords != null && card.Keywords.Contains(keyword))
            return true;

        if (card.CanonicalKeywords != null)
        {
            foreach (var kw in card.CanonicalKeywords)
            {
                if (kw == keyword)
                    return true;
            }
        }

        return false;
    }
}