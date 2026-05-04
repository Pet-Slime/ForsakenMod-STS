using System.Threading.Tasks;
using System.Collections.Generic;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenUnholyPactCard : ForsakenModCard
{
    private int _empowerCount = 2;

    public ForsakenUnholyPactCard()
        : base(
            1, // ✅ cost 1
            CardType.Skill,
            CardRarity.Uncommon,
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
        var player = this.Owner!;
        var creature = player.Creature;

        if (creature == null)
            return;

        // ------------------
        // DRAW 2
        // ------------------
        await CardPileCmd.Draw(ctx, 2, player);

        // ------------------
        // EMPOWER (discard + sum)
        // ------------------
        int empowerValue = await DiscardValueHelper.DiscardAndSum(
            ctx,
            player,
            _empowerCount,
            this);

        if (empowerValue <= 0)
            return;

        // ------------------
        // APPLY TO GHOULS
        // ------------------
        var queue = GhoulComponent.Get(creature);
        if (queue == null)
            return;

        queue.AddStacksToAll(empowerValue);
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.EnergyCost.UpgradeBy(-1);
    }
}