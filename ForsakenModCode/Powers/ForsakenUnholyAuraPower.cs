using MegaCrit.Sts2.Core.Entities.Powers;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenUnholyAuraPower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    private bool _createsUpgradedPlagues;

    public void SetCreatesUpgradedPlagues(bool value)
    {
        _createsUpgradedPlagues = value;
    }

    public bool ShouldUpgradeGeneratedPlagues()
    {
        return _createsUpgradedPlagues;
    }
}