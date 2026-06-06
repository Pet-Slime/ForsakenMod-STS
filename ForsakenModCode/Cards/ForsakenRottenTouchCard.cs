using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Interfaces;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenRottenTouchCard
    : ForsakenModCard,
      IGoldGlowProvider
{
    public
        ForsakenRottenTouchCard()
        : base(
            0,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // KEYWORDS
    // Exhaust only if NOT upgraded
    // -------------------------------------------------
    public override
        IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {
            if (
                !this.IsUpgraded
            )
            {
                yield return
                    CardKeyword
                        .Exhaust;
            }
        }
    }

    // -------------------------------------------------
    // HOVER TIPS
    // -------------------------------------------------
    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            yield return
                HoverTipFactory
                    .FromKeyword(
                        ForsakenKeywords
                            .Virulent
                    );

            yield return
                HoverTipFactory
                    .FromKeyword(
                        ForsakenKeywords
                            .Plagued
                    );
        }
    }

    // -------------------------------------------------
    // RED GLOW
    // -------------------------------------------------
    protected override bool
        ShouldGlowRedInternal
    {
        get
        {
            return
                !HasValidTargets(
                    this.Owner
                );
        }
    }

    // -------------------------------------------------
    // GOLD GLOW
    // -------------------------------------------------
    public bool
        ShouldApplyGoldGlow(
            CardModel card)
    {
        return
            HasValidTargets(
                this.Owner
            );
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        if (
            !HasValidTargets(
                this.Owner
            )
        )
        {
            return;
        }

        int maxTargets =
            this.IsUpgraded
                ? 2
                : 1;

        var selected =
            await CardSelectCmd
                .FromHand(
                    ctx,
                    this.Owner,
                    new CardSelectorPrefs(
                        this
                            .SelectionScreenPrompt,
                        1,
                        maxTargets
                    ),
                    IsValidTarget,
                    this
                );

        foreach (
            var card
            in selected
        )
        {
            if (
                card == null
            )
            {
                continue;
            }

            // ------------------
            // VIRULENT
            // ------------------
            if (
                !HasKeyword(
                    card,
                    ForsakenKeywords
                        .Virulent
                )
            )
            {
                card.AddKeyword(
                    ForsakenKeywords
                        .Virulent
                );
            }

            // ------------------
            // PLAGUED
            // ------------------
            if (
                !HasKeyword(
                    card,
                    ForsakenKeywords
                        .Plagued
                )
            )
            {
                card.AddKeyword(
                    ForsakenKeywords
                        .Plagued
                );
            }

            // ------------------
            // DISCARD
            // ------------------
            await CardCmd
                .Discard(
                    ctx,
                    card
                );
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // Select up to 2 cards
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
    }

    // -------------------------------------------------
    // HELPERS
    // -------------------------------------------------
    private static bool
        HasValidTargets(
            Player owner)
    {
        return
            PileType
                .Hand
                .GetPile(
                    owner
                )
                .Cards
                .Any(
                    IsValidTarget
                );
    }

    private static bool
        IsValidTarget(
            CardModel card)
    {
        return true;
    }

    private static bool
        HasKeyword(
            CardModel card,
            CardKeyword keyword)
    {
        return
            card
                .Keywords
                .Contains(
                    keyword
                )
            ||
            card
                .CanonicalKeywords
                .Contains(
                    keyword
                );
    }
}