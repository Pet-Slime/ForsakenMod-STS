using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenDarkWhispersCard
    : ForsakenModCard
{
    private const int
        BaseEmpower =
            1;

    public
        ForsakenDarkWhispersCard()
        : base(
            cost: 2,
            type: CardType.Skill,
            rarity: CardRarity.Uncommon,
            target: TargetType.Self)
    {
    }

    private bool
        IsActive;

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            foreach (
                var variable
                in base
                    .CanonicalVars
            )
            {
                yield return
                    variable;
            }

            yield return
                new DynamicVar(
                    "Empower",
                    BaseEmpower
                );
        }
    }

    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override
        IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {
            yield return
                ForsakenKeywords
                    .Empower;
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        var owner =
            this.Owner;

        if (
            owner == null
        )
        {
            return;
        }

        // ------------------
        // ACTIVATE
        // THIS TURN
        // ------------------
        IsActive =
            true;

        // ------------------
        // EMPOWER
        // ------------------
        int drawAmount =
            await DiscardValueHelper
                .DiscardAndSum(
                    ctx,
                    owner,
                    this
                        .DynamicVars[
                            "Empower"
                        ]
                        .IntValue,
                    this
                );

        // ------------------
        // DRAW X
        // ------------------
        if (
            drawAmount > 0
        )
        {
            await CardPileCmd
                .Draw(
                    ctx,
                    drawAmount,
                    owner
                );
        }
    }

    // -------------------------------------------------
    // CARD DISCARDED
    // VIRULENT ONLY
    // -------------------------------------------------
    public override async Task
        AfterCardDiscarded(
            PlayerChoiceContext ctx,
            CardModel card)
    {
        if (
            !IsActive
        )
        {
            return;
        }

        if (
            !card
                .Keywords
                .Contains(
                    ForsakenKeywords
                        .Virulent
                )
        )
        {
            return;
        }

        // ------------------
        // MUST STILL
        // BE IN DISCARD
        // ------------------
        if (
            card
                .Pile
                ?.Type
            !=
            PileType
                .Discard
        )
        {
            return;
        }

        await CardCmd
            .AutoPlay(
                new ThrowingPlayerChoiceContext(),
                card,
                null
            );
    }

    // -------------------------------------------------
    // END TURN
    // REMOVE EFFECT
    // -------------------------------------------------
    public override Task
        AfterTurnEnd(
            PlayerChoiceContext ctx,
            CombatSide side)
    {
        if (
            this.Owner
                ?.Creature
                ?.Side
            != side
        )
        {
            return Task.CompletedTask;
        }

        IsActive =
            false;

        return Task.CompletedTask;
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .EnergyCost
            .UpgradeBy(
                -1
            );
    }
}