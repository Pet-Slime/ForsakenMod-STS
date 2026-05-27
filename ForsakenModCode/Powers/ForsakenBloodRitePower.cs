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


    public override async Task
        AfterCurrentHpChanged(
            Creature creature,
            decimal delta)
    {
        if (
            creature
            != this.Owner
        )
        {
            return;
        }
        
        if (
            delta <= 0
        )
        {
            return;
        }
        
        var player =
            this.Owner
                .Player;

        if (
            player == null
        )
        {
            return;
        }

        this.Flash();
        
        var combatState =
            creature
                .CombatState;

        if (
            combatState == null
        )
        {
            return;
        }
        
        var ctx =
            new HookPlayerChoiceContext(
                this,
                player
                    .NetId,
                combatState,
                GameActionType
                    .Combat
            );

        await CardPileCmd
            .Draw(
                ctx,
                this.Amount,
                player
            );
    }
}