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
        bool hasValid = hand.Cards.Any(c =>
            c.Type == CardType.Attack &&
            !HasKeyword(c, ForsakenKeywords.Virulent) &&
            !HasKeyword(c, ForsakenKeywords.Plagued));

        if (!hasValid)
            return;

        // ------------------
        // SELECT
        // ------------------
        var selected = (await CardSelectCmd.FromHand(
            ctx,
            this.Owner,
            new CardSelectorPrefs(this.SelectionScreenPrompt, _selectCount),
            c =>
                c.Type == CardType.Attack &&
                !HasKeyword(c, ForsakenKeywords.Virulent) &&
                !HasKeyword(c, ForsakenKeywords.Plagued),
            this
        )).ToList();

        if (selected.Count == 0)
            return;

        // ------------------
        // APPLY + DISCARD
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

    // ------------------
    // KEYWORD HELPER
    // ------------------
    private static bool HasKeyword(CardModel card, CardKeyword keyword)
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