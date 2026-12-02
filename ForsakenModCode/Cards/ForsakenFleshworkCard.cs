using ForsakenMod.ForsakenModCode.Powers;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenFleshworkCard()
    : ForsakenModCard(3, CardType.Power, CardRarity.Ancient, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ForsakenHoverTips.Ghoul, ForsakenHoverTips.Raise, ForsakenHoverTips.Abomination];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
        => await PowerCmd.Apply<ForsakenFleshworkPower>(context, Owner.Creature, 1, Owner.Creature, this);

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
