using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Powers;



public sealed class ForsakenUnholyAuraPower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public bool CreatesUpgradedPlagues;
}