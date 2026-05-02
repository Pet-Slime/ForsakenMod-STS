using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenPestilenceCard : ForsakenModCard
{
    public ForsakenPestilenceCard()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    // ------------------
    // KEYWORDS
    // ------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            // Exhaust only when NOT upgraded
            if (!this.IsUpgraded)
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
        var exhaustPile = PileType.Exhaust
            .GetPile(this.Owner)
            .Cards;

        if (exhaustPile.Count == 0)
            return;

        var virulentCards = exhaustPile
            .Where(c => c.Keywords.Contains(ForsakenKeywords.Virulent))
            .ToList();

        if (virulentCards.Count == 0)
            return;

        foreach (var card in virulentCards)
        {
            await CardPileCmd.Add(card, PileType.Discard);
        }
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        // No exhaust now (handled via CanonicalKeywords)
    }
}