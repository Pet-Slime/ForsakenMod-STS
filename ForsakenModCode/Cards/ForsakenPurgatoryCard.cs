using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenPurgatoryCard : ForsakenModCard
{
    public ForsakenPurgatoryCard()
        : base(
            3,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.Self)
    {
    }

    // ------------------
    // KEYWORDS
    // ------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Exhaust;
        }
    }

    // ------------------
    // COST MODIFIER
    // ------------------
    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        decimal currentCost,
        out decimal modifiedCost)
    {
        modifiedCost = currentCost;

        if (card != this)
            return false;

        var discard = PileType.Discard.GetPile(this.Owner);

        if (discard.Cards.Count >= 15)
        {
            modifiedCost = 0;
            return true;
        }

        return false;
    }

    // ------------------
    // EFFECT
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var drawPile = PileType.Draw.GetPile(this.Owner);

        int amount = drawPile.Cards.Count;

        if (amount <= 0)
            return;

        await CardPileCmd.Draw(
            ctx,
            amount,
            this.Owner
        );
    }
    
    public bool ShouldApplyGoldGlow(CardModel card)
    {
        var discard = PileType.Discard.GetPile(this.Owner);
        return discard.Cards.Count >= 15;
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        this.RemoveKeyword(CardKeyword.Exhaust);
    }
}