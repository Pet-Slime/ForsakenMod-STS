using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenWotfCard : ForsakenModCard
{
    private const int CostIncrease = 2;

    public ForsakenWotfCard()
        : base(
            cost: 0,
            type: CardType.Skill,
            rarity: CardRarity.Uncommon,
            target: TargetType.Self)
    {
    }

    // Ethereal
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Ethereal;
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var owner = this.Owner;

        var discard = owner.Piles.First(p => p.Type == PileType.Discard);

        if (discard.Cards.Count == 0)
            return;

        var selected = await CardSelectCmd.FromSimpleGrid(
            ctx,
            discard.Cards,
            owner,
            new CardSelectorPrefs(this.SelectionScreenPrompt, 1)
        );

        var card = selected.FirstOrDefault();

        if (card == null)
            return;

        // Move to hand
        await CardPileCmd.Add(card, PileType.Hand);

        // Increase cost THIS TURN (ignore X-cost)
        if (!card.EnergyCost.CostsX)
        {
            int currentCost = card.EnergyCost.GetWithModifiers(CostModifiers.All);
            card.EnergyCost.SetThisTurnOrUntilPlayed(currentCost + CostIncrease);
        }
    }

    protected override void OnUpgrade()
    {
        

        this.RemoveKeyword(CardKeyword.Ethereal);
    }
}