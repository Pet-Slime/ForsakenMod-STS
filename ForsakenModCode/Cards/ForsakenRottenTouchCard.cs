using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenRottenTouchCard : ForsakenModCard
{
    private int _selectCount = 1;

    public ForsakenRottenTouchCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Uncommon,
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
    // GLOW (RED = no valid targets)
    // ------------------
    public bool ShouldApplyRedGlow(CardModel card)
    {
        var hand = PileType.Hand.GetPile(this.Owner);

        return !hand.Cards.Any(c =>
            c.Type == CardType.Attack &&
            !c.Keywords.Contains(ForsakenKeywords.Virulent) &&
            !c.Keywords.Contains(ForsakenKeywords.Plagued));
    }

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var hand = PileType.Hand.GetPile(this.Owner);

        // ------------------
        // VALID TARGET CHECK
        // ------------------
        if (!hand.Cards.Any(c =>
            c.Type == CardType.Attack &&
            !c.Keywords.Contains(ForsakenKeywords.Virulent) &&
            !c.Keywords.Contains(ForsakenKeywords.Plagued)))
            return;

        // ------------------
        // SELECT (materialized to avoid multiple enumeration)
        // ------------------
        var selected = (await CardSelectCmd.FromHand(
            ctx,
            this.Owner,
            new CardSelectorPrefs(this.SelectionScreenPrompt, _selectCount),
            (CardModel c) =>
                c.Type == CardType.Attack &&
                !c.Keywords.Contains(ForsakenKeywords.Virulent) &&
                !c.Keywords.Contains(ForsakenKeywords.Plagued),
            this
        )).ToList();

        if (selected.Count == 0)
            return;

        // ------------------
        // APPLY EFFECT
        // ------------------
        foreach (var card in selected)
        {
            card.AddKeyword(ForsakenKeywords.Virulent);
            card.AddKeyword(ForsakenKeywords.Plagued);

            await CardCmd.Discard(ctx, card);
        }
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        _selectCount = 2;
    }
}