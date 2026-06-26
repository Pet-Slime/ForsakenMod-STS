using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenPestilenceCard
    : ForsakenModCard
{
    public
        ForsakenPestilenceCard()
        : base(
            2,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.Self)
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
            // Exhaust only
            // when NOT upgraded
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
    // PLAY
    // -------------------------------------------------
    protected override
        async Task OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        var exhaustPile =
            PileType
                .Exhaust
                .GetPile(
                    this.Owner
                )
                .Cards;

        if (
            exhaustPile.Count
            == 0
        )
        {
            return;
        }

        // -----------------------------
        // VIRULENT ONLY
        // -----------------------------
        var virulentCards =
            exhaustPile
                .Where(
                    c =>
                        c.Keywords
                            .Contains(
                                ForsakenKeywords
                                    .Virulent
                            )
                )
                .ToList();

        if (
            virulentCards.Count
            == 0
        )
        {
            return;
        }

        var results =
            new List<
                CardPileAddResult>();

        // -----------------------------
        // COPY TO DISCARD
        // -----------------------------
        foreach (
            var card
            in virulentCards
        )
        {
            var clone =
                card
                    .CreateClone();

            var result =
                await CardPileCmd
                    .AddGeneratedCardToCombat(
                        clone,
                        PileType
                            .Discard,
                        clone.Owner
                    );

            results.Add(
                result
            );
        }

        // -----------------------------
        // PREVIEW
        // -----------------------------
        CardCmd
            .PreviewCardPileAdd(
                results
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override
        void OnUpgrade()
    {
        // Exhaust removed
        // via keywords
    }
}