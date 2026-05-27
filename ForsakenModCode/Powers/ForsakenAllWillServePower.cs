using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;


namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenAllWillServePower
    : ForsakenModPower
{
    public override PowerType
        Type
        => PowerType.Buff;

    public override PowerStackType
        StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // GHOUL DIED
    // -------------------------------------------------
    public async Task
        OnGhoulDeath(
            PlayerChoiceContext ctx)
    {
        this.Flash();

        this.SetAmount(
            this.Amount + 1
        );

        await Task.CompletedTask;
    }
}