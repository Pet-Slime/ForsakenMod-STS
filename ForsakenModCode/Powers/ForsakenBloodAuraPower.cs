using System.Threading.Tasks;

using BaseLib.Abstracts;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenBloodAuraPower
    : CustomPowerModel
{
    public override PowerType
        Type =>
        PowerType.Buff;

    public override
        PowerStackType
        StackType =>
        PowerStackType.Counter;

    public override bool
        ShouldScaleInMultiplayer =>
        true;

    // -------------------------------------------------
    // TURN END
    // -------------------------------------------------
    public override async Task
        AfterTurnEnd(
            PlayerChoiceContext ctx,
            CombatSide side)
    {
        // -----------------------------
        // ONLY OWNER TURN
        // -----------------------------
        if (
            side
            != this.Owner.Side
            || this.Owner.IsDead
        )
        {
            return;
        }

        // -----------------------------
        // VFX FLASH
        // -----------------------------
        this.Flash();

        // -----------------------------
        // HEAL
        // -----------------------------
        await CreatureCmd
            .Heal(
                this.Owner,
                this.Amount
            );

        // -----------------------------
        // TICK DOWN
        // -----------------------------
        await PowerCmd
            .Decrement(
                this
            );
    }
}