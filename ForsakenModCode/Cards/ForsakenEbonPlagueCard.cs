using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace ForsakenMod.ForsakenModCode.Cards;


[Pool(typeof(StatusCardPool))]
public sealed class ForsakenEbonPlagueCard : PlagueCard
{
    public ForsakenEbonPlagueCard()
        : base(
            cost: 1,
            target: TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DynamicVar("Stacks", 1);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        await PowerCmd.Apply<EbonPlaguePower>(
            ctx,
            play.Target,
            this.DynamicVars["Stacks"].IntValue,
            this.Owner.Creature,
            this);
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            foreach (var tip in base.ExtraHoverTips)
                yield return tip;

            yield return HoverTipFactory.FromPower<EbonPlaguePower>();
        }
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars["Stacks"].UpgradeValueBy(1);
    }
}