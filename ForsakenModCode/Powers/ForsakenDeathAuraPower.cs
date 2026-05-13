using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Commands;

using ForsakenMod.ForsakenModCode.Ghouls;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenDeathAuraPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    // -------------------------------------------------
    // TURN START
    // -------------------------------------------------
    // -------------------------------------------------
// TURN START
// -------------------------------------------------
    public override async Task
        AfterSideTurnStart(
            CombatSide side,
            CombatState combatState)
    {
        if (
            side
            != this.Owner.Side
        )
        {
            return;
        }

        this.Flash();

        var creature =
            this.Owner;

        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        // -----------------------------
        // ONLY IF SPACE EXISTS
        // -----------------------------
        if (
            queue.Ghouls.Count
            >= queue.Capacity
        )
        {
            return;
        }

        int raiseAmount =
            (int)this.Amount;

        var ghoul =
            new GhoulModel(
                raiseAmount
            );

        await queue.Channel(
            ghoul,
            new ThrowingPlayerChoiceContext()
        );
    }

    // -------------------------------------------------
    // APPLY / REMOVE
    // -------------------------------------------------
    public override async Task AfterApplied(
        Creature source,
        MegaCrit.Sts2.Core.Models.CardModel? sourceCard)
    {
        await base.AfterApplied(source, sourceCard);
        // No UI updates needed anymore
    }

    public override async Task AfterRemoved(
        Creature source)
    {
        await base.AfterRemoved(source);
        // No UI updates needed anymore
    }
}