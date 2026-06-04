using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenDarkBargainPower
    : ForsakenModPower
{
    public override PowerType Type
        => PowerType.Debuff;

    public override PowerStackType StackType
        => PowerStackType.Counter;

    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (card.Owner?.Creature != this.Owner)
            return false;

        modifiedCost =
            originalCost + this.Amount;

        return true;
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext ctx,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(this.Owner))
            return;

        await PowerCmd.Remove(this);
    }
}