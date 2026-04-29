using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Commands;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenMarchOfDarknessCard : ForsakenModCard
{
    private const int BaseEmpower = 2;
    private const int UpgradeEmpower = 1;

    private const int DrawAmount = 2;
    private const int Multiplier = 2;

    public ForsakenMarchOfDarknessCard()
        : base(
            cost: 2,
            type: CardType.Skill,
            rarity: CardRarity.Uncommon,
            target: TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Empower;
            yield return ForsakenKeywords.Raise;
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new CardsVar(BaseEmpower);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var player = this.Owner;

        // -----------------------------
        // STEP 1: DRAW FIRST
        // -----------------------------
        await CardPileCmd.Draw(ctx, DrawAmount, player);

        // Wait so cards visually enter hand before selection
        await Cmd.CustomScaledWait(0.2f, 0.4f);

        // -----------------------------
        // STEP 2: DISCARD + SUM
        // -----------------------------
        int total = await DiscardValueHelper.DiscardAndSum(
            ctx,
            player,
            this.DynamicVars.Cards.IntValue,
            this
        );

        if (total <= 0)
            return;

        // -----------------------------
        // STEP 3: MULTIPLY
        // -----------------------------
        total *= Multiplier;

        // -----------------------------
        // STEP 4: RAISE
        // -----------------------------
        await RaiseHelper.ApplyRaise(
            ctx,
            player.Creature,
            total
        );
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Cards.UpgradeValueBy(UpgradeEmpower);
    }
}