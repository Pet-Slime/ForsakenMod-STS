using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenRunicEmpowermentCard : ForsakenModCard
{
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

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            // Choose 2 cards base, 3 upgraded
            yield return new CardsVar(2);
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
        var selected = await CardSelectCmd.FromHand(
            ctx,
            this.Owner,
            new CardSelectorPrefs(
                this.SelectionScreenPrompt,
                0,
                this.DynamicVars.Cards.IntValue),
            null,
            this);

        foreach (var card in selected)
        {
            // +2 permanent combat cost
            if (!card.EnergyCost.CostsX &&
                card.EnergyCost.GetWithModifiers(CostModifiers.None) >= 0)
            {
                card.EnergyCost.AddThisCombat(2);
            }

            // Replay 1
            card.BaseReplayCount += 1;

            // Permanently Exhaust
            CardCmd.ApplyKeyword(card, CardKeyword.Exhaust);
        }
    }

    protected override void OnUpgrade()
    {
        // Choose 2 -> 3
        this.DynamicVars.Cards.UpgradeValueBy(1M);
    }
}