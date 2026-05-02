using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenDarkTransformationCard : ForsakenModCard
{
    public ForsakenDarkTransformationCard()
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
    // FLAG (manual Raise)
    // ------------------
    public bool HandlesOwnRaise => true;

    // ------------------
    // HOVER
    // ------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(ForsakenKeywords.Raise)
    ];

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner?.Creature;
        var owner = this.Owner;

        if (creature == null || owner == null)
            return;

        // ------------------
        // 1. CONSUME GHOUL
        // ------------------
        int ghoulValue = await GhoulHelper.ConsumeGhoul(ctx, creature);

        if (ghoulValue <= 0)
            return;

        // ------------------
        // 2. ADD TO CORPSE PILE
        // ------------------
        await CorpsePileHelper.AddOrStack(
            ctx,
            owner,
            this.CombatState,
            ghoulValue
        );

        // ------------------
        // 3. RAISE DOUBLE
        // ------------------
        int raiseAmount = ghoulValue * 2;

        await RaiseHelper.ApplyRaise(
            ctx,
            creature,
            raiseAmount
        );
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
        // optional: make it not exhaust
        this.RemoveKeyword(CardKeyword.Exhaust);
    }
}