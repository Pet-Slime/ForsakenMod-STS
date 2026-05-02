using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Combat;

namespace ForsakenMod.ForsakenModCode.Relics;


public class ForsakenPlagueRelicUpgraded : ForsakenModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    
    // ------------------
    // TURN START TRIGGER
    // ------------------
    public override Task AfterSideTurnStart(
        CombatSide side,
        CombatState combatState)
    {
        if (side != CombatSide.Player)
            return Task.CompletedTask;

        TaskHelper.RunSafely(DoEffect());
        return Task.CompletedTask;
    }

    // ------------------
    // EFFECT (same as base relic)
    // ------------------
    private async Task DoEffect()
    {
        var owner = Owner;
        var runState = owner?.Creature?.CombatState?.RunState;

        if (owner == null || runState == null)
            return;

        var plagues = PlagueRegistry.GetAllPlagues().ToList();
        if (plagues.Count == 0)
            return;

        var template = runState.Rng.CombatTargets.NextItem(plagues);
        if (template == null)
            return;

        var sourceCard =
            PileType.Draw.GetPile(owner).Cards.FirstOrDefault()
            ?? PileType.Discard.GetPile(owner).Cards.FirstOrDefault();

        if (sourceCard?.CardScope == null)
            return;

        var newCard = sourceCard.CardScope.CreateCard(template, owner);

        Flash();

        await CardPileCmd.Add(
            newCard,
            PileType.Hand.GetPile(owner),
            CardPilePosition.Top,
            null,
            false
        );
    }
}