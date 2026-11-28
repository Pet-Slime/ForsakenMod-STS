using BaseLib.Abstracts;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Models;

public sealed class CorruptedModel() : CustomSingletonModel(CustomSingletonModel.HookType.Combat)
{
    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card.CloneOf is { } source && card.Keywords.Contains(ForsakenKeywords.Corrupted)
            && CorruptedHelper.GetAmount(source) is > 0 and var amount)
            CorruptedHelper.GetOrCreate(card).Amount = amount;

        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        var card = play.Card;
        if (CorruptedHelper.GetAmount(card) > 0)
        {
            CardCmd.RemoveKeyword(card, ForsakenKeywords.Corrupted);
            CorruptedHelper.Remove(card);
        }
        return Task.CompletedTask;
    }
}
