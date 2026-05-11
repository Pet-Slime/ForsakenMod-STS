using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Interfaces;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenRottenTouchCard
    : ForsakenModCard,
      IGoldGlowProvider
{
    private int _selectCount = 1;

    public ForsakenRottenTouchCard()
        : base(
            0,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Exhaust;
        }
    }

    // -------------------------------------------------
    // RED GLOW
    // -------------------------------------------------
    protected override bool ShouldGlowRedInternal
    {
        get
        {
            var owner = this.Owner;
            if (owner == null)
                return false;

            return !HasValidTargets(owner);
        }
    }

    // -------------------------------------------------
    // GOLD GLOW
    // -------------------------------------------------
    public bool ShouldApplyGoldGlow(
        CardModel card)
    {
        var owner = this.Owner;
        if (owner == null)
            return false;

        var hand =
            PileType.Hand.GetPile(owner);

        if (hand == null)
            return false;

        // Gold if 2+ valid targets
        return hand.Cards.Count(
            IsValidTarget
        ) >= 2;
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var hand =
            PileType.Hand.GetPile(this.Owner);

        if (hand == null)
            return;

        // -------------------------------------------------
        // VALID TARGET CHECK
        // -------------------------------------------------
        bool hasValid =
            hand.Cards.Any(
                IsValidTarget
            );

        if (!hasValid)
            return;

        // -------------------------------------------------
        // SELECT
        // -------------------------------------------------
        var selected =
            (
                await CardSelectCmd.FromHand(
                    ctx,
                    this.Owner,
                    new CardSelectorPrefs(
                        this.SelectionScreenPrompt,
                        _selectCount
                    ),
                    IsValidTarget,
                    this
                )
            )
            .ToList();

        if (selected.Count == 0)
            return;

        // -------------------------------------------------
        // APPLY + DISCARD
        // -------------------------------------------------
        foreach (var card in selected)
        {
            // ------------------
            // ADD VIRULENT
            // ------------------
            if (
                !HasKeyword(
                    card,
                    ForsakenKeywords.Virulent
                )
            )
            {
                card.AddKeyword(
                    ForsakenKeywords.Virulent
                );
            }

            // ------------------
            // ADD PLAGUED
            // ------------------
            if (
                !HasKeyword(
                    card,
                    ForsakenKeywords.Plagued
                )
            )
            {
                card.AddKeyword(
                    ForsakenKeywords.Plagued
                );
            }

            // ------------------
            // DISCARD
            // ------------------
            await CardCmd.Discard(
                ctx,
                card
            );
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        _selectCount = 2;
    }

    // -------------------------------------------------
    // HELPERS
    // -------------------------------------------------
    private static bool HasValidTargets(
        Player owner)
    {
        var hand =
            PileType.Hand.GetPile(owner);

        if (hand == null)
            return false;

        return hand.Cards.Any(
            IsValidTarget
        );
    }

    private static bool IsValidTarget(
        CardModel card)
    {
        if (card.Type != CardType.Attack)
            return false;

        bool hasVirulent =
            HasKeyword(
                card,
                ForsakenKeywords.Virulent
            );

        bool hasPlagued =
            HasKeyword(
                card,
                ForsakenKeywords.Plagued
            );

        // valid if missing either keyword
        return !hasVirulent || !hasPlagued;
    }

    private static bool HasKeyword(
        CardModel card,
        CardKeyword keyword)
    {
        if (
            card.Keywords != null
            && card.Keywords.Contains(keyword)
        )
        {
            return true;
        }

        if (card.CanonicalKeywords != null)
        {
            foreach (
                var kw
                in card.CanonicalKeywords
            )
            {
                if (kw == keyword)
                    return true;
            }
        }

        return false;
    }
}