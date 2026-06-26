using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Relics;

public sealed class
    ForsakenPlagueRelic
    : ForsakenModRelic
{
    public override RelicRarity
        Rarity
        => RelicRarity.Starter;

    public override RelicModel
        GetUpgradeReplacement()
    {
        return ModelDb
            .Relic<ForsakenPlagueRelicUpgraded>();
    }

    // -------------------------------------------------
    // COMBAT START
    // -------------------------------------------------
    public override async Task
        BeforeCombatStart()
    {
        var owner =
            this.Owner;

        var runState =
            owner.RunState;

        // ------------------
        // GET PLAGUES
        // ------------------
        var plagues =
            PlagueRegistry
                .GetAllPlagues()
                .ToList();

        if (
            plagues.Count == 0
        )
        {
            return;
        }

        // ------------------
        // CARD GENERATION RNG
        // ------------------
        var template =
            runState
                .Rng
                .CombatCardGeneration
                .NextItem(
                    plagues
                );

        if (
            template == null
        )
        {
            return;
        }

        // ------------------
        // CREATE CARD
        // ------------------
        var drawPile =
            PileType
                .Draw
                .GetPile(
                    owner
                );

        var discardPile =
            PileType
                .Discard
                .GetPile(
                    owner
                );

        var sourceCard =
            drawPile
                .Cards
                .FirstOrDefault()

            ??

            discardPile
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

        var newCard =
            sourceCard
                .CardScope
                .CreateCard(
                    template,
                    owner
                );

        this.Flash();

        await CardPileCmd
            .AddGeneratedCardToCombat(
                newCard,
                PileType.Hand,
                owner
            );
    }
}