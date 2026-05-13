using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Ghouls;
using MegaCrit.Sts2.Core.Commands;

namespace ForsakenMod.ForsakenModCode.Powers;


public sealed class ForsakenFoulBulwarkPower
    : ForsakenModPower
{
    // -------------------------------------------------
    // POWER TYPE
    // -------------------------------------------------
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // END TURN
    // -------------------------------------------------
    public override async Task AfterTurnEnd(
        PlayerChoiceContext ctx,
        CombatSide side)
    {
        if (side != CombatSide.Player)
            return;

        var owner = this.Owner;
        if (owner == null)
            return;

        var queue = GhoulComponent.Get(owner);
        if (queue == null)
            return;

        await queue.ConsumeAllForBlock(
            ctx,
            owner
        );
        {
            if (side != this.Owner.Side)
                return;

            await PowerCmd.Remove(this);
        }
    }
    
    
    

}