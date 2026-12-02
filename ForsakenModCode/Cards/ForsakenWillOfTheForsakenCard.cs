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

public sealed class ForsakenWillOfTheForsakenCard()
    : ForsakenModCard(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override string Name => "wotf_card";
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        IsUpgraded ? [ForsakenKeywords.Empower] : [CardKeyword.Ethereal, ForsakenKeywords.Empower];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int value = await DiscardValueHelper.DiscardAndSum(context, Owner, int.MaxValue, this);
        if (value <= 0 || Owner.Creature.IsDead || CombatManager.Instance.IsOverOrEnding)
            return;

        var discard = PileType.Discard.GetPile(Owner);
        int openHandSlots = CardPile.MaxCardsInHand - PileType.Hand.GetPile(Owner).Cards.Count;
        int max = Math.Min(value, Math.Min(openHandSlots, discard.Cards.Count));
        if (max <= 0)
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 0, max);
        var selected = await CardSelectCmd.FromCombatPile(context, discard, Owner, prefs);
        await CardPileCmd.Add(selected.Where(card => card.Pile == discard).ToArray(), PileType.Hand);
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Ethereal);
}
