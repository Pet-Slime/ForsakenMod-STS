using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Ghouls;
using MegaCrit.Sts2.Core.HoverTips;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenOpenTheGravesCard
    : ForsakenModCard
{
    public
        ForsakenOpenTheGravesCard()
        : base(
            cost: 1,
            type: CardType.Skill,
            rarity: CardRarity.Rare,
            target: TargetType.Self)
    {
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
                CardKeyword
                    .Exhaust;
            yield return
                ForsakenKeywords
                    .Raise;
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

        var creature =
            owner
                ?.Creature;

        if (
            owner == null
            ||
            creature == null
        )
        {
            return;
        }

        // ------------------
        // GHOUL QUEUE
        // ------------------
        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        // ------------------
        // CONSUME LARGEST
        // ------------------
        int raiseValue =
            await queue
                .ConsumeLargestGhoul(
                    ctx
                );

        if (
            raiseValue <= 0
        )
        {
            return;
        }

        // ------------------
        // CARD CREATION SOURCE
        // ------------------
        var sourceCard =
            PileType
                .Draw
                .GetPile(
                    owner
                )
                .Cards
                .FirstOrDefault()

            ??

            PileType
                .Discard
                .GetPile(
                    owner
                )
                .Cards
                .FirstOrDefault();

        if (
            sourceCard
                ?.CardScope
            == null
        )
        {
            return;
        }

        // ------------------
        // CREATE UNDEATHS
        // ------------------
        for (
            int i = 0;
            i < raiseValue;
            i++
        )
        {
            var plague =
                sourceCard
                    .CardScope
                    .CreateCard<
                        ForsakenUndeathPlagueCard>(
                        owner
                    );

            await CardPileCmd
                .Add(
                    plague,
                    PileType
                        .Discard
                        .GetPile(
                            owner
                        )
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
            var creature =
                this.Owner
                    ?.Creature;

            if (
                creature == null
            )
            {
                return false;
            }

            var queue =
                GhoulComponent
                    .Get(
                        creature
                    );

            return
                queue == null
                ||
                queue
                    .Ghouls
                    .Count
                == 0;
        }
    }
// -------------------------------------------------
// HOVER
// -------------------------------------------------
    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            yield return
                HoverTipFactory
                    .FromCard<
                        ForsakenUndeathPlagueCard>();
        }
    }
    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this.AddKeyword(
            CardKeyword
                .Retain
        );
    }
}