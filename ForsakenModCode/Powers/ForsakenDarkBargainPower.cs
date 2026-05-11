using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Powers;


public sealed class ForsakenDarkBargainPower
    : ForsakenModPower
{
    // -------------------------------------------------
    // POWER TYPE
    // -------------------------------------------------
    public override PowerType Type
        => PowerType.Debuff;

    public override PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // MODIFY COST
    // -------------------------------------------------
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

    // -------------------------------------------------
    // REMOVE END TURN
    // -------------------------------------------------
    public override async Task AfterTurnEnd(
        PlayerChoiceContext ctx,
        CombatSide side)
    {
        if (side != this.Owner.Side)
            return;

        await PowerCmd.Remove(this);
    }
}