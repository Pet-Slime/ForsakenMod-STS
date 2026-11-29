using MegaCrit.Sts2.Core.Entities.Powers;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenUnholyAuraPower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    private const string UpgradesPlaguesKey = "UpgradesPlagues";

    private BoolVar UpgradesPlagues => (BoolVar)DynamicVars[UpgradesPlaguesKey];
    public bool CreatesUpgradedPlagues => UpgradesPlagues.BoolVal;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new BoolVar(UpgradesPlaguesKey)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ForsakenHoverTips.PlagueCards];

    public void SetCreatesUpgradedPlagues(bool value) => UpgradesPlagues.BoolVal |= value;
}
