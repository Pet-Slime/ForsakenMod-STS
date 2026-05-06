using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;

using ForsakenMod.ForsakenModCode.Ghouls;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ForsakenMod.ForsakenModCode.Powers;

 
public sealed class ForsakenDeathAuraPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    // ------------------
    // TURN START
    // ------------------
    public override async Task AfterSideTurnStart(
        CombatSide side,
        CombatState combatState)
    {
        if (side != this.Owner.Side)
            return;

        this.Flash();

        var creature = this.Owner;
        var queue = GhoulComponent.GetOrCreate(creature);

        int raiseAmount = (int)this.Amount;

        // ------------------
        // FILL EMPTY SLOTS ONLY
        // ------------------
        int openSlots = queue.Capacity - queue.Ghouls.Count;

        if (openSlots <= 0)
            return;

        for (int i = 0; i < openSlots; i++)
        {
            var ghoul = new GhoulModel(raiseAmount);
            await queue.Channel(ghoul, new ThrowingPlayerChoiceContext());
        }
    }
}