using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenRedThirstCard()
    : ForsakenModCard(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [ForsakenTags.Blood];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, ForsakenKeywords.Empower];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [ForsakenHoverTips.BloodCards, EnergyHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int energy = await DiscardValueHelper.DiscardAndSum(context, Owner, int.MaxValue, this);
        if (energy > 0 && Owner.Creature.IsAlive && !CombatManager.Instance.IsOverOrEnding)
            await PlayerCmd.GainEnergy(energy, Owner);
    }

    protected override void OnUpgrade() => AddKeyword(CardKeyword.Retain);
}
