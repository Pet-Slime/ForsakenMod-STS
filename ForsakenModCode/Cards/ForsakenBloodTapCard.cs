using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Players;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Interfaces;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenBloodTapCard : ForsakenModCard, IGoldGlowProvider
{
    public ForsakenBloodTapCard()
        : base(
            2,
            CardType.Power,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Exhaust;
        }
    }
    protected override HashSet<CardTag> CanonicalTags
    {
        get
        {
            return new HashSet<CardTag>
            {
                ForsakenTags.Blood
            };
        }
    }

    // -------------------------------------------------
    // RED GLOW (no valid targets)
    // -------------------------------------------------
    protected override bool ShouldGlowRedInternal
    {
        get
        {
            var owner = this.Owner;
            if (owner == null)
                return false;

            return !HasBloodInDraw(owner);
        }
    }

    // -------------------------------------------------
    // GOLD GLOW (has valid targets)
    // -------------------------------------------------
    public bool ShouldApplyGoldGlow(CardModel card)
    {
        var owner = this.Owner;
        if (owner == null)
            return false;

        return HasBloodInDraw(owner);
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var player = this.Owner;
        var drawPile = PileType.Draw.GetPile(player);

        if (drawPile == null || drawPile.Cards.Count == 0)
            return;

        // ------------------
        // FIND BLOOD CARDS
        // ------------------
        var bloodCards = drawPile.Cards
            .Where(c => c.Tags.Contains(ForsakenTags.Blood))
            .ToList();

        if (bloodCards.Count == 0)
            return;

        // ------------------
        // MOVE TO HAND (EXACT PULL)
        // ------------------
        foreach (var card in bloodCards)
        {
            await CardPileCmd.Add(
                card,
                PileType.Hand.GetPile(player)
            );
        }
    }

    // -------------------------------------------------
    // HELPERS
    // -------------------------------------------------
    private static bool HasBloodInDraw(Player owner)
    {
        return PileType.Draw
            .GetPile(owner)
            .Cards
            .Any(c => c.Tags.Contains(ForsakenTags.Blood));
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.RemoveKeyword(CardKeyword.Exhaust);
    }
}