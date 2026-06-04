using System.Threading.Tasks;

using BaseLib.Abstracts;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

using Godot;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Models;

public sealed class
    CorruptedModel
    : CustomSingletonModel
{
    public
        CorruptedModel()
        : base(
            receiveCombatHooks: true,
            receiveRunHooks: false)
    {
    }

    // -------------------------------------------------
    // AFTER CARD PLAYED
    // REMOVE CORRUPTED
    // -------------------------------------------------
    public override Task
        AfterCardPlayed(
            PlayerChoiceContext ctx,
            CardPlay cardPlay)
    {

        var card =
            cardPlay
                ?.Card;

        if (
            card == null
        )
        {
            return Task
                .CompletedTask;
        }

        int corruption =
            CorruptedHelper
                .GetAmount(
                    card
                );
        

        if (
            corruption
            <= 0
        )
        {
            return Task
                .CompletedTask;
        }
        

        CardCmd
            .RemoveKeyword(
                card,
                ForsakenKeywords
                    .Corrupted
            );

        CorruptedHelper
            .Remove(
                card
            );

        return Task
            .CompletedTask;
    }
    
    public override async Task
        AfterCardDrawn(
            PlayerChoiceContext ctx,
            CardModel card,
            bool fromHandDraw)
    {
        GD.Print(
            $"[CORRUPTED TEST] {card.GetType().Name}"
        );

        await Task.CompletedTask;
    }
}