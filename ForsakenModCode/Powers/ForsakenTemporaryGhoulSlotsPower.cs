using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Combat;

using ForsakenMod.ForsakenModCode.Ghouls;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenTemporaryGhoulSlotsPower
    : ForsakenModPower
{
    public override PowerType
        Type
        => PowerType.Buff;

    public override PowerStackType
        StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // AFTER APPLIED
    // -------------------------------------------------
    public override Task
        AfterApplied(
            Creature? applier,
            CardModel? cardSource)
    {
        var queue =
            GhoulComponent
                .GetOrCreate(
                    this.Owner
                );

        queue
            .AddTemporaryCapacity(
                this.Amount
            );

        return Task.CompletedTask;
    }

    // -------------------------------------------------
    // END OF OWNER TURN
    // -------------------------------------------------
    public override async Task
        AfterTurnEnd(
            PlayerChoiceContext ctx,
            CombatSide side)
    {
        if (
            side
            != this.Owner.Side
        )
        {
            return;
        }

        await PowerCmd
            .Remove(
                this
            );
    }

    // -------------------------------------------------
    // AFTER REMOVED
    // -------------------------------------------------
    public override Task
        AfterRemoved(
            Creature oldOwner)
    {
        var queue =
            GhoulComponent
                .GetOrCreate(
                    oldOwner
                );

        queue
            .RemoveTemporaryCapacity(
                this.Amount
            );

        return Task.CompletedTask;
    }
}