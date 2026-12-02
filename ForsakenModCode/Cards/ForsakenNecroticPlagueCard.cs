using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using System;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using System.Collections.Generic;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace ForsakenMod.ForsakenModCode.Cards;


[Pool(typeof(StatusCardPool))]
public sealed class ForsakenNecroticPlagueCard : PlagueCard
{
    protected override string Name => "necro_plague_card";
    private const int BaseStacks = 5;
    private const int UpgradeStacks = 3;

    public ForsakenNecroticPlagueCard()
        : base(
            cost: 3,
            target: TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DynamicVar("Stacks", BaseStacks);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        await PowerCmd.Apply<NecroticPlaguePower>(
            ctx,
            play.Target,
            this.DynamicVars["Stacks"].IntValue,
            this.Owner.Creature,
            this
        );
    }

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            foreach (var tip in base.ExtraHoverTips)
                yield return tip;

            yield return HoverTipFactory.FromPower<NecroticPlaguePower>();
        }
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars["Stacks"].UpgradeValueBy(UpgradeStacks);
    }
}