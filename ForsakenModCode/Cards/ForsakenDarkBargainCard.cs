using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenDarkBargainCard
    : ForsakenModCard
{
    private const string ExtraCostKey =
        "ExtraCost";

    public ForsakenDarkBargainCard()
        : base(
            cost: 0,
            type: CardType.Skill,
            rarity: CardRarity.Common,
            target: TargetType.Self)
    {
    }

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return new EnergyVar(
                this.IsUpgraded ? 3 : 2
            );

            yield return new EnergyVar(
                ExtraCostKey,
                1
            );
        }
    }

    // -------------------------------------------------
    // HOVER
    // -------------------------------------------------
    protected override IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            yield return this.EnergyHoverTip;
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(
            this.Owner.Creature,
            "Cast",
            this.Owner.Character.CastAnimDelay
        );

        // -------------------------------------------------
        // GAIN ENERGY
        // -------------------------------------------------
        await PlayerCmd.GainEnergy(
            this.DynamicVars.Energy.BaseValue,
            this.Owner
        );

        // -------------------------------------------------
        // COST INCREASE
        // -------------------------------------------------
        await PowerCmd.Apply<
            ForsakenDarkBargainPower>(
            this.Owner.Creature,
            this.DynamicVars[
                ExtraCostKey
            ].BaseValue,
            this.Owner.Creature,
            this
        );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        // handled dynamically
    }
}