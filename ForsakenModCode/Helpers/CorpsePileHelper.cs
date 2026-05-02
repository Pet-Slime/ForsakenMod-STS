using ForsakenMod.ForsakenModCode.Cards;
using Godot;

namespace ForsakenMod.ForsakenModCode.Helpers;

using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

public static class CorpsePileHelper
{
    public static async Task AddOrStack(
        PlayerChoiceContext ctx,
        Player owner,
        CombatState combat,
        int amount = 1)
    {
        GD.Print($"[Forsaken] CorpsePile AddOrStack: {amount}");

        if (combat == null || amount <= 0)
            return;

        var discard = PileType.Discard.GetPile(owner);

        var existing = discard.Cards
            .OfType<ForsakenCorpsePileCard>()
            .FirstOrDefault();

        // ------------------
        // STACK EXISTING
        // ------------------
        if (existing != null)
        {
            existing.SetRaiseAmount(
                existing.RaiseAmount + amount
            );

            // refresh here too
            ForsakenUIHelper.Refresh(owner);
            return;
        }

        // ------------------
        // CREATE NEW
        // ------------------
        var card = combat.CreateCard<ForsakenCorpsePileCard>(owner);

        card.SetRaiseAmount(amount);

        await CardPileCmd.AddGeneratedCardToCombat(
            card,
            PileType.Discard,
            true
        );

        // refresh here
        ForsakenUIHelper.Refresh(owner);
    }
}