using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenDeathPactCard : ForsakenModCard
{
    private const int BaseRaise = 4;
    private const int UpgradeRaise = 3;

    public ForsakenDeathPactCard()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    // ------------------
    // KEYWORDS
    // ------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Exhaust;
            yield return ForsakenKeywords.Raise;
        }
    }

    // ------------------
    // VARS
    // ------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new RaiseDynamicVar(BaseRaise);
        }
    }

    // ------------------
    // FLAG: handle Raise manually
    // ------------------
    public bool HandlesOwnRaise => true;

    // ------------------
    // HOVER
    // ------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<PlatingPower>()
    ];

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay cardPlay)
    {
        var creature = this.Owner?.Creature;
        if (creature == null)
            return;

        int raiseAmount = this.DynamicVars["Raise"].IntValue;

        // ------------------
        // 1. RAISE FIRST
        // ------------------
        await RaiseHelper.ApplyRaise(
            ctx,
            creature,
            raiseAmount
        );

        // ------------------
        // 2. CONSUME GHOUL → PLATING
        // ------------------
        int value = await GhoulHelper.ConsumeGhoul(ctx, creature);

        if (value > 0)
        {
            await PowerCmd.Apply<PlatingPower>(
                creature,
                value,
                creature,
                this
            );
        }
    }

    // ------------------
    // GLOW
    // ------------------
    public bool ShouldApplyGoldGlow(CardModel card)
    {
        var creature = this.Owner?.Creature;
        if (creature == null)
            return false;

        return GhoulHelper.HasGhoul(creature);
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        this.AddKeyword(CardKeyword.Retain);
        this.DynamicVars["Raise"].UpgradeValueBy(UpgradeRaise);
    }
}