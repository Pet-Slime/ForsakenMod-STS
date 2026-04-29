using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenCorpseExplodeCard : ForsakenModCard
{
    public ForsakenCorpseExplodeCard()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DynamicVar("Raise", 4);
        }
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<CorpseExplodePower>()
    ];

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

        await RaiseHelper.ApplyRaise(
            ctx,
            creature,
            this.DynamicVars["Raise"].IntValue
        );
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars["Raise"].UpgradeValueBy(3M);
    }
}