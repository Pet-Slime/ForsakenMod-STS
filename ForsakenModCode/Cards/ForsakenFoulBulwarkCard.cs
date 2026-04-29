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

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenFoulBulwarkCard : ForsakenModCard
{
    private const int BaseBlock = 8;
    private const int UpgradeBlock = 2;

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
            yield return ForsakenKeywords.Plagued;
        }
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new BlockVar(BaseBlock, ValueProp.Move);
        }
    }

    // -----------------------------
    // EFFECT
    // -----------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        await CreatureCmd.GainBlock(
            this.Owner.Creature,
            this.DynamicVars.Block,
            play
        );
    }

    // -----------------------------
    // UPGRADE
    // -----------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Block.UpgradeValueBy(UpgradeBlock);
    }
}