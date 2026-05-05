using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Cards;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Keywords;

public class PlaguedModel : AbstractModel, ICustomModel
{
    public override bool ShouldReceiveCombatHooks => true;

    public async Task AfterCardPlayed(
        PlayerChoiceContext ctx,
        CardModel card)
    {
        if (card.Keywords == null)
            return;

        if (!card.Keywords.Contains(ForsakenKeywords.Plagued))
            return;

        // YOUR EFFECT
        await PlaguedHelper.TriggerIfPlagued(ctx, card);
    }
}