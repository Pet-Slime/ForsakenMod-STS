using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using System.Collections.Generic;

namespace ForsakenMod.ForsakenModCode.Powers;


public sealed class RaiseEnergyPower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            yield return HoverTipFactory.ForEnergy(this);
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new EnergyVar(1);
        }
    }


    public async Task OnRaise(PlayerChoiceContext ctx)
    {
        if (this.Owner?.Player == null)
            return;

        this.Flash();

        await PlayerCmd.GainEnergy(
            this.Amount,
            this.Owner.Player
        );
    }
}