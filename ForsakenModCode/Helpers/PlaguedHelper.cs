using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Cards;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class PlaguedHelper
{
    public static void Apply(CardModel card)
    {
        card.AddKeyword(ForsakenKeywords.Plagued);
    }

    public static bool IsPlagued(CardModel card)
    {
        if (card.Keywords.Contains(ForsakenKeywords.Plagued))
            return true;

        if (HasUnholyAura(card) &&
            card.Type == CardType.Attack)
            return true;

        return false;
    }

    public static bool HasUnholyAura(CardModel card)
    {
        if (card?.Owner?.Creature == null)
            return false;

        return card.Owner.Creature.Powers
            .Any(p => p is ForsakenUnholyAuraPower);
    }

    public static async Task TriggerIfPlagued(
        PlayerChoiceContext ctx,
        CardModel source)
    {
        if (!IsPlagued(source))
            return;

        await AddRandomPlagueToHand(ctx, source);
    }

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

        bool shouldUpgradePlague = source.IsUpgraded;

        var aura = source.Owner.Creature.Powers
            .OfType<ForsakenUnholyAuraPower>()
            .FirstOrDefault();

        if (aura != null && aura.CreatesUpgradedPlagues)
        {
            shouldUpgradePlague = true;
        }

        if (shouldUpgradePlague && created.IsUpgradable)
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