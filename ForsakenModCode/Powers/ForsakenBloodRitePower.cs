using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenBloodRitePower
    : ForsakenModPower
{
    public override PowerType Type
        => PowerType.Buff;

    public override PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // GHOUL DIED
    // -------------------------------------------------
    public async Task OnGhoulDied()
    {
        this.Flash();

        await CreatureCmd.Heal(
            this.Owner,
            this.Amount
        );
    }
}