using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Cards;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class PlaguedHelper
{
    public static async Task AddRandomPlagueToHand(
        PlayerChoiceContext ctx,
        CardModel source)
    {
        var options = ModelDb
            .CardPool<TokenCardPool>()
            .AllCards
            .Where(c => c is PlagueCard)
            .ToList();

        if (options.Count == 0)
            return;

        var randomCard =
            source.Owner.RunState.Rng.CombatCardSelection.NextItem(options);

        if (randomCard == null)
            return;

        var combat = source.CombatState;
        if (combat == null)
            return;

        var created = combat.CreateCard(
            ModelDb.GetById<CardModel>(randomCard.Id),
            source.Owner);

        if (source.IsUpgraded && created.IsUpgradable)
        {
            created.UpgradeInternal();
            created.FinalizeUpgradeInternal();
        }

        await CardPileCmd.AddGeneratedCardToCombat(
            created,
            PileType.Hand,
            true);
    }
}