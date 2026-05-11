using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Powers;


public sealed class ForsakenRestlessDeadPower
    : ForsakenModPower
{
    // -------------------------------------------------
    // POWER TYPE
    // -------------------------------------------------
    public override PowerType Type
        => PowerType.Buff;

    public override PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // NEXT TURN
    // -------------------------------------------------
    public override async Task AfterSideTurnStart(
        CombatSide side,
        CombatState combatState)
    {
        if (side != CombatSide.Player)
            return;

        var owner = this.Owner;
        if (owner == null)
            return;

        // ------------------
        // MODIFIED RAISE
        // ------------------
        int raiseAmount =
            RaiseHelper.GetModifiedRaise(
                owner,
                this.Amount
            );

        // ------------------
        // CHANNEL
        // ------------------
        var queue =
            GhoulComponent.GetOrCreate(
                owner
            );

        await queue.Channel(
            new GhoulModel(
                raiseAmount
            ),
            new ThrowingPlayerChoiceContext()
        );

        // ------------------
        // REMOVE
        // ------------------
        await PowerCmd.Remove(this);
    }
}