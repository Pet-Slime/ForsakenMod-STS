using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenBloodPactCard : ForsakenModCard
{
    private int _empowerCount = 1;
    private int _multiplier = 2;

    public ForsakenBloodPactCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Common,
            TargetType.Self)
    {
    }
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Empower;
        }
    }
    public override bool GainsBlock => true;

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        // Gain 5 Block
        await CreatureCmd.GainBlock(
            this.Owner.Creature,
            5M,
            ValueProp.Move,
            play);

        // Empower 1:
        // Discard up to 1 card, sum its cost
        int empowerValue = await DiscardValueHelper.DiscardAndSum(
            ctx,
            this.Owner,
            _empowerCount,
            this);

        if (empowerValue <= 0)
            return;

        decimal bonusBlock = empowerValue * _multiplier;

        // Gain additional Block
        await CreatureCmd.GainBlock(
            this.Owner.Creature,
            bonusBlock,
            ValueProp.Move,
            play);
    }

    protected override void OnUpgrade()
    {
        _multiplier = 3;
    }
}