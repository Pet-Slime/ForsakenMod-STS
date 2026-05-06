using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenDeathAuraCard : ForsakenModCard
{
    private const string RaiseKey = "RaisePerTurn";

    public ForsakenDeathAuraCard()
        : base(
            1,
            CardType.Power,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    // ------------------
    // VARS
    // ------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DynamicVar(RaiseKey, 4);
        }
    }

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(
            this.Owner.Creature,
            "Cast",
            this.Owner.Character.CastAnimDelay
        );

        await PowerCmd.Apply<ForsakenDeathAuraPower>(
            this.Owner.Creature,
            this.DynamicVars[RaiseKey].BaseValue,
            this.Owner.Creature,
            this
        );
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars[RaiseKey].UpgradeValueBy(2);
    }
}