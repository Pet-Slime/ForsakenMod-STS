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

        var scope = card.CardScope;
        if (scope == null)
            return;

        var newCard = scope.CreateCard(template, owner);

        // ------------------
        // UPGRADE LOGIC (FIXED)
        // ------------------

        bool shouldUpgrade = false;

        // 1. Source card upgraded
        if (card.IsUpgraded)
            shouldUpgrade = true;

        // 2. Unholy Aura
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
        var handPile = PileType.Hand.GetPile(owner);
        await CardPileCmd.Add(newCard, handPile);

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

        var scope = source.CardScope;
        if (scope == null)
            return null;

        var newCard = scope.CreateCard(template, owner);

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
}