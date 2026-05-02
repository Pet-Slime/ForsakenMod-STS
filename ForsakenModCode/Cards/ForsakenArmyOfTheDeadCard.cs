using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenArmyOfTheDeadCard : ForsakenModCard
{
    private int _repeatCount = 4;

    public ForsakenArmyOfTheDeadCard()
        : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    // ------------------
    // KEYWORDS
    // ------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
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
            yield return new RaiseDynamicVar(8);
        }
    }

    // ------------------
    // IMPORTANT: manual Raise handling
    // ------------------
    public bool HandlesOwnRaise => true;

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner.Creature;

        int raiseValue = this.DynamicVars["Raise"].IntValue;

        for (int i = 0; i < _repeatCount; i++)
        {
            await RaiseHelper.ApplyRaise(
                ctx,
                creature,
                raiseValue
            );

            await Cmd.CustomScaledWait(0.1f, 0.2f);
        }
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        _repeatCount += 2;
    }
}