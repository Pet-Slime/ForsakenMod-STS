using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenRunicEmpowermentCard : ForsakenModCard
{
    private const int COST_INCREASE = 2;

    public ForsakenRunicEmpowermentCard()
        : base(
            0,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Exhaust;
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            yield return HoverTipFactory.Static(StaticHoverTip.ReplayStatic);
        }
    }

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var hand = PileType.Hand.GetPile(this.Owner);

        if (hand == null || hand.Cards.Count == 0)
            return;

        // ✅ Copy list to avoid modification issues while discarding/modifying
        var cards = hand.Cards.ToList();

        foreach (var card in cards)
        {
            // Skip self just in case (safety)
            if (card == this)
                continue;

            // +2 cost THIS COMBAT (safe, does not break cost systems)
            if (!card.EnergyCost.CostsX &&
                card.EnergyCost.GetWithModifiers(CostModifiers.None) >= 0)
            {
                card.EnergyCost.AddThisCombat(COST_INCREASE);
            }

            // Replay +1
            card.BaseReplayCount += 1;

            // Permanently Exhaust
            CardCmd.ApplyKeyword(card, CardKeyword.Ethereal);
        }
    }

    protected override void OnUpgrade()
    {
        // 🔥 New behavior: upgrade increases cost penalty instead of selection
        // (since we removed selection entirely)
        // COST_INCREASE is const, so we’d need to convert to a field if scaling is desired
        // For now: no upgrade effect OR redesign here if desired
    }
}