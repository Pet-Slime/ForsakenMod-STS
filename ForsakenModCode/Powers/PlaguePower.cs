using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace ForsakenMod.ForsakenModCode.Powers;

public abstract class PlaguePower : CustomPowerModel
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
}