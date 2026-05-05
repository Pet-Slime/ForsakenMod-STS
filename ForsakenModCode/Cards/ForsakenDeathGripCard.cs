using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenDeathGripCard : ForsakenModCard
{
    private int _empowerCount = 1;

    public ForsakenDeathGripCard()
        : base(
            0,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.AnyEnemy)
    {
    }

    // ------------------
    // KEYWORDS
    // ------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Empower;
            yield return CardKeyword.Exhaust;
        }
    }

    // ------------------
    // HOVER TIPS
    // ------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            yield return HoverTipFactory.FromPower<StrengthPower>();
            yield return HoverTipFactory.FromPower<WeakPower>();
        }
    }

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        var target = play.Target;

        // ------------------
        // DRAW FIRST
        // ------------------
        await CardPileCmd.Draw(
            ctx,
            1,
            this.Owner
        );

        // ------------------
        // EMPOWER
        // ------------------
        int value = await DiscardValueHelper.DiscardAndSum(
            ctx,
            this.Owner,
            _empowerCount,
            this
        );

        if (value <= 0)
            return;

        // ------------------
        // APPLY EFFECTS
        // ------------------

        await PowerCmd.Apply<ForsakenTempStrengthLossPower>(
            target,
            value,
            this.Owner.Creature,
            this
        );

        // Apply Weak
        await PowerCmd.Apply<WeakPower>(
            target,
            value,
            this.Owner.Creature,
            this
        );
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        _empowerCount = 2;
    }
}