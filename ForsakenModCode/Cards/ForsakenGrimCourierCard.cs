using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenGrimCourierCard()
    : ForsakenModCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    private const string DiscountKey = "Discount";

    public override IEnumerable<CardKeyword> CanonicalKeywords => [ForsakenKeywords.Empower];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Empower", 1), new DynamicVar(DiscountKey, 1)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [.. base.ExtraHoverTips, ForsakenHoverTips.Consume, ForsakenHoverTips.Ghoul, ForsakenHoverTips.Virulent];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int count = await DiscardValueHelper.DiscardAndSum(context, Owner, DynamicVars["Empower"].IntValue, this);
        if (count <= 0 || GhoulComponent.Get(Owner.Creature) is not { } queue)
            return;

        int consumed = await queue.ConsumeSmallestGhouls(context, count);
        if (consumed == 0 || Owner.Creature.IsDead)
            return;

        int discount = DynamicVars[DiscountKey].IntValue;
        var drawnCards = await PlagueDrawChain.DrawFollowingReplacements(context, Owner, consumed);
        if (CombatManager.Instance.IsOverOrEnding || Owner.Creature.IsDead)
            return;

        foreach (var card in drawnCards)
        {
            if (card.Owner != Owner || card.Pile?.Type != PileType.Hand
                || card.Keywords.Contains(ForsakenKeywords.Virulent) || card.EnergyCost.CostsX)
                continue;

            card.EnergyCost.AddThisTurn(-discount);
            card.InvokeEnergyCostChanged();
        }
    }

    protected override void OnUpgrade() => DynamicVars[DiscountKey].UpgradeValueBy(1);
}
