using BaseLib.Utils;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace ForsakenMod.ForsakenModCode.Cards;

[Pool(typeof(TokenCardPool))]
public sealed class ForsakenCorpsePileCard : ForsakenModCard
{
    // ------------------
    // INTERNAL VALUE (SOURCE OF TRUTH)
    // ------------------
    public int RaiseAmount { get; private set; }

    public ForsakenCorpsePileCard()
        : base(0, CardType.Skill, CardRarity.Token, TargetType.Self)
    {
    }

    // ------------------
    // VALUE MANAGEMENT
    // ------------------
    public void SetRaiseAmount(int amount)
    {
        RaiseAmount = amount;
        SyncCost();
    }

    public void AddRaiseAmount(int amount)
    {
        RaiseAmount += amount;
        SyncCost();
    }

    private void SyncCost()
    {
        // Keep UI + engine in sync
        this.EnergyCost.SetThisCombat(RaiseAmount);
        this.InvokeEnergyCostChanged();
    }

    // ------------------
    // KEYWORDS
    // ------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Virulent;
            yield return CardKeyword.Exhaust;
        }
    }

    // ------------------
    // HOVER
    // ------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            yield return HoverTipFactory.FromKeyword(ForsakenKeywords.Virulent);
        }
    }

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner?.Creature;
        if (creature == null)
            return;

        if (RaiseAmount <= 0)
            return;

        await RaiseHelper.ApplyRaise(
            ctx,
            creature,
            RaiseAmount
        );
    }
}