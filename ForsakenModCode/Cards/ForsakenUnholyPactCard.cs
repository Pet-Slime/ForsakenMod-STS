using System.Threading.Tasks;
using System.Collections.Generic;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;

using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenUnholyPactCard : ForsakenModCard
{
    private const int EmpowerCount = 2;

    public ForsakenUnholyPactCard()
        : base(
            2,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // KEYWORD
    // -------------------------------------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Empower;
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var player = this.Owner;

        // ------------------
        // DRAW 2
        // ------------------
        await CardPileCmd.Draw(ctx, 2, player);
        
        // ------------------
        // LET VIRULENT / DRAW
        // CHAIN RESOLVE
        // ------------------
        await Cmd.CustomScaledWait(
            0.2f,
            0.35f
        );

        // ------------------
        // EMPOWER (discard + sum)
        // ------------------
        int empowerValue = await DiscardValueHelper.DiscardAndSum(
            ctx,
            player,
            EmpowerCount,
            this);

        if (empowerValue <= 0)
            return;

        // ------------------
        // GENERATE PLAGUES
        // ------------------
        for (int i = 0; i < empowerValue; i++)
        {
            var plague = PlaguedHelper.CreateRandomPlague(
                this,
                PileType.Discard,
                autoAdd: false);

            if (plague == null)
                continue;
            
            if (this.IsUpgraded)
            {
                CardCmd.Upgrade(plague);
            }

            await CardPileCmd.Add(
                plague,
                PileType.Discard.GetPile(player));
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        // No stat change — upgrade changes behavior
    }
}