using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenBloodRitePower
    : ForsakenModPower
{
    public override
        PowerType Type
        => PowerType.Buff;

    public override
        PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // WHEN HEALED
    // -------------------------------------------------
    public override async Task
        AfterCurrentHpChanged(
            Creature creature,
            decimal delta)
    {
        // Not us
        if (creature != this.Owner)
            return;

        // Only healing
        if (delta <= 0)
            return;

        // Need player owner
        var player =
            this.Owner.Player;

        if (player == null)
            return;

        this.Flash();

        // Hook context needed for draw
        var ctx =
            new HookPlayerChoiceContext(
                this,
                player.NetId,
                creature.CombatState,
                GameActionType.Combat
            );

        await CardPileCmd.Draw(
            ctx,
            1,
            player
        );
    }
}