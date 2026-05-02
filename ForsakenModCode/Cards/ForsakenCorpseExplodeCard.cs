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
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenCorpseExplodeCard : ForsakenModCard
{
    private const int BaseRaise = 4;
    private const int UpgradeRaise = 3;

    public ForsakenCorpseExplodeCard()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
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
            yield return new RaiseDynamicVar(BaseRaise);
        }
    }

    // ------------------
    // HOVER
    // ------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<CorpseExplodePower>()
    ];

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner.Creature;

        await PowerCmd.Apply<CorpseExplodePower>(
            creature,
            1,
            creature,
            this
        );

        // Raise handled by global hook
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars["Raise"].UpgradeValueBy(UpgradeRaise);
    }
}