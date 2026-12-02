using BaseLib.Abstracts;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Models;

public sealed class DiscardExitModel() : CustomSingletonModel(CustomSingletonModel.HookType.Combat)
{
    public override Task AfterCardChangedPiles(CardModel card, PileType oldPileType, AbstractModel? clonedBy)
    {
        if (oldPileType == PileType.Discard && card.Pile?.Type != PileType.Discard
            && card.CombatState != null && card.Owner.Creature.IsAlive && !CombatManager.Instance.IsOverOrEnding
            && card is IDiscardExitCard effect)
            return effect.OnDiscardExit();

        return Task.CompletedTask;
    }
}
