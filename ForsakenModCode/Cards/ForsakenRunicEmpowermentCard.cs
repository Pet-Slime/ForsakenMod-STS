using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Localization;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenRunicEmpowermentCard : ForsakenModCard
{
    private const int CostIncrease = 1;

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
        var owner = this.Owner;

        var prefs = new CardSelectorPrefs(
            new LocString("card_selection", "GENERIC_SELECT"),
            0,
            2
        );

        var selected = await CardSelectCmd.FromHand(
            ctx,
            owner,
            prefs,
            c => c != this,
            this
        );
        
        foreach (var card in selected)
        {
            if (!card.EnergyCost.CostsX &&
                card.EnergyCost.GetWithModifiers(CostModifiers.None) >= 0)
            {
                card.EnergyCost.AddThisCombat(CostIncrease);
            }

            card.BaseReplayCount += 1;

            CardCmd.ApplyKeyword(card, CardKeyword.Ethereal);
        }
    }

    protected override void OnUpgrade()
    {

    }
}