using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenGraveTitheCard()
    : ForsakenModCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self), IDiscardExitCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new RaiseDynamicVar(6), new EnergyVar(1)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [ForsakenKeywords.Raise];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.Ghoul, EnergyHoverTip];

    protected override Task OnPlay(PlayerChoiceContext context, CardPlay play)
        => RaiseHelper.Raise(Owner.Creature, context, DynamicVars[RaiseDynamicVar.Key].IntValue);

    Task IDiscardExitCard.OnDiscardExit() => PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);

    protected override void OnUpgrade()
    {
        DynamicVars[RaiseDynamicVar.Key].UpgradeValueBy(2);
        DynamicVars.Energy.UpgradeValueBy(1);
    }
}
