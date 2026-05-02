using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Relics;


public class ForsakenPlagueRelic : ForsakenModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    // ------------------
    // COMBAT START
    // ------------------
    public override async Task BeforeCombatStart()
    {
        await DoEffect();
    }

    // ------------------
    // EFFECT
    // ------------------
    private async Task DoEffect()
    {
        var owner = Owner;
        if (owner == null)
            return;

        var runState = owner.RunState;
        if (runState == null)
            return;

        var plagues = PlagueRegistry.GetAllPlagues().ToList();
        if (plagues.Count == 0)
            return;

        var template = runState.Rng.CombatTargets.NextItem(plagues);
        if (template == null)
            return;

        // ------------------
        // CARD CREATION SOURCE
        // ------------------
        var drawPile = PileType.Draw.GetPile(owner);
        var discardPile = PileType.Discard.GetPile(owner);

        var sourceCard =
            drawPile.Cards.FirstOrDefault()
            ?? discardPile.Cards.FirstOrDefault();

        if (sourceCard?.CardScope == null)
            return;

        var newCard = sourceCard.CardScope.CreateCard(template, owner);

        Flash();

        await CardPileCmd.Add(
            (CardModel)newCard,
            PileType.Hand.GetPile(owner),
            CardPilePosition.Top,
            null,
            false
        );
    }
}