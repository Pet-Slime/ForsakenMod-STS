using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenBloodAuraCard()
    : ForsakenModCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [ForsakenTags.Blood];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, HoverTipFactory.FromPower<RegenPower>(), ForsakenHoverTips.BloodCards];

    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<RegenPower>(3)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var creature = Owner.Creature;
        await PowerCmd.Apply<RegenPower>(context, creature, DynamicVars["RegenPower"].BaseValue, creature, this);
        await PowerCmd.Apply<ForsakenHeartwellPower>(context, creature, 1, creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["RegenPower"].UpgradeValueBy(1);
}
