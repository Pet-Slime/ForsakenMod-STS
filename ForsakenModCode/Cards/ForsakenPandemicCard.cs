using ForsakenMod.ForsakenModCode.Powers;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenPandemicCard()
    : ForsakenModCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [ForsakenKeywords.Virulent];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ForsakenPandemicPower>(3)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
        => await PowerCmd.Apply<ForsakenPandemicPower>(
            context, Owner.Creature, DynamicVars["ForsakenPandemicPower"].IntValue, Owner.Creature, this);

    protected override void OnUpgrade() => DynamicVars["ForsakenPandemicPower"].UpgradeValueBy(1);
}
