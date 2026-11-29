using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenCloakOfShadowsCard()
    : ForsakenModCard(3, CardType.Skill, CardRarity.Uncommon, TargetType.Self), IDiscardExitCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(21, ValueProp.Move), new DynamicVar("DiscardBlock", 7)];
    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
        => await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);

    async Task IDiscardExitCard.OnDiscardExit()
        => await CreatureCmd.GainBlock(Owner.Creature, DynamicVars["DiscardBlock"].BaseValue, ValueProp.Unpowered, null);

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(9);
}
