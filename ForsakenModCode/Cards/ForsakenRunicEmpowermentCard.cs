using MegaCrit.Sts2.Core.CardSelection;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenRunicEmpowermentCard()
    : ForsakenModCard(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, ForsakenKeywords.Empower];
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.ReplayStatic), HoverTipFactory.FromKeyword(CardKeyword.Ethereal)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int value = await DiscardValueHelper.DiscardAndSum(context, Owner, 2, this);
        if (value <= 0 || Owner.Creature.IsDead || CombatManager.Instance.IsOverOrEnding)
            return;

        var hand = PileType.Hand.GetPile(Owner);
        int max = Math.Min(value, hand.Cards.Count(card => card != this));
        if (max <= 0)
            return;

        var selected = await CardSelectCmd.FromHand(context, Owner,
            new CardSelectorPrefs(SelectionScreenPrompt, 0, max), card => card != this, this);
        foreach (var card in selected)
        {
            if (card.Pile != hand)
                continue;
            card.BaseReplayCount += 1;
            CardCmd.ApplyKeyword(card, CardKeyword.Ethereal);
        }
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
