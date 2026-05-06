using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenBoneShieldCard : ForsakenModCard
{
    private int _multiplier = 2;

    public ForsakenBoneShieldCard()
        : base(
            3,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // TAGS
    // -------------------------------------------------
    protected override HashSet<CardTag> CanonicalTags =>
        new()
        {
            ForsakenTags.Blood
        };

    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Empower;
        }
    }

    public override bool GainsBlock => true;

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var player = this.Owner;
        var creature = player.Creature;

        // ------------------
        // EMPOWER (ENTIRE HAND)
        // ------------------
        int handCount = PileType.Hand.GetPile(player)?.Cards.Count ?? 0;

        if (handCount <= 0)
            return;

        int empowerValue = await DiscardValueHelper.DiscardAndSum(
            ctx,
            player,
            handCount, // ✔ whole hand
            this
        );

        if (empowerValue <= 0)
            return;

        // ------------------
        // CALCULATE BLOCK
        // ------------------
        decimal block = empowerValue * _multiplier;

        // ------------------
        // GAIN BLOCK
        // ------------------
        await CreatureCmd.GainBlock(
            creature,
            block,
            ValueProp.Move,
            play);
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.EnergyCost.UpgradeBy(-1);
        _multiplier = 3;
    }
}