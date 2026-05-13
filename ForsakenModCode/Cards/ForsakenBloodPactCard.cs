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
            0,
            CardType.Skill,
            CardRarity.Basic,
            TargetType.Self)
    {
    }
    protected override HashSet<CardTag> CanonicalTags
    {
        get
        {
            return new HashSet<CardTag>
            {
                ForsakenTags.Blood
            };
        }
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
        // ------------------
        // DRAW FIRST
        // ------------------
        await CardPileCmd.Draw(
            ctx,
            1,
            this.Owner
        );

        // ------------------
        // LET VIRULENT / DRAW
        // CHAIN RESOLVE
        // ------------------
        await Cmd.CustomScaledWait(
            0.2f,
            0.35f
        );

        // ------------------
        // BASE BLOCK
        // ------------------
        decimal totalBlock =
            5M;

        // ------------------
        // EMPOWER
        // ------------------
        int empowerValue =
            await DiscardValueHelper
                .DiscardAndSum(
                    ctx,
                    this.Owner,
                    _empowerCount,
                    this
                );

        if (empowerValue > 0)
        {
            totalBlock +=
                empowerValue
                * _multiplier;
        }

        // ------------------
        // BLOCK
        // ------------------
        await CreatureCmd
            .GainBlock(
                this.Owner.Creature,
                totalBlock,
                ValueProp.Move,
                play
            );
    }

    protected override void OnUpgrade()
    {
        _multiplier = 3;
    }
}