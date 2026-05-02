using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;
using Godot;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenFoulBulwarkCard : ForsakenModCard
{
    private const int BaseBlock = 8;
    private const int UpgradeBlock = 2;

    private const int BaseRaise = 8;
    private const int UpgradeRaise = 2;

    public ForsakenFoulBulwarkCard()
        : base(
            cost: 1,
            type: CardType.Skill,
            rarity: CardRarity.Common,
            target: TargetType.Self)
    {
    }

    // -----------------------------
    // KEYWORDS
    // -----------------------------
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Raise;
        }
    }

    // -----------------------------
    // VARIABLES
    // -----------------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new BlockVar(BaseBlock, ValueProp.Move);
            yield return new RaiseDynamicVar(BaseRaise);
        }
    }

    // -----------------------------
    // EFFECT
    // -----------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner.Creature;

        await CreatureCmd.GainBlock(
            creature,
            this.DynamicVars.Block,
            play
        );
        

        // Raise handled by global hook
        if (play?.Card != this)
            return;
    }

    // -----------------------------
    // UPGRADE
    // -----------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Block.UpgradeValueBy(UpgradeBlock);
        this.DynamicVars["Raise"].UpgradeValueBy(UpgradeRaise);
    }
}