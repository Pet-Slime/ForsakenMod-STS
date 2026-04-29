using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenDeathAuraCard : ForsakenModCard
{
    private const int EnergyPerRaise = 1;

    public ForsakenDeathAuraCard()
        : base(
            cost: 3,
            type: CardType.Power,
            rarity: CardRarity.Rare,
            target: TargetType.Self)
    {
    }

    // -----------------------------------------
    // DISPLAY VALUE
    // -----------------------------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new EnergyVar(EnergyPerRaise);
        }
    }

    // -----------------------------------------
    // TOOLTIP
    // -----------------------------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            yield return HoverTipFactory.ForEnergy(this);
        }
    }

    // -----------------------------------------
    // EFFECT
    // -----------------------------------------
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await PowerCmd.Apply<RaiseEnergyPower>(
            this.Owner.Creature,
            EnergyPerRaise,
            this.Owner.Creature,
            this
        );
    }

    // -----------------------------------------
    // UPGRADE
    // -----------------------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars["Energy"].UpgradeValueBy(1);
    }
}