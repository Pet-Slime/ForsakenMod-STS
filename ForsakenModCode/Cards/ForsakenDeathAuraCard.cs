using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.Powers;
using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenDeathAuraCard : ForsakenModCard
{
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
            yield return new RaiseDynamicVar(4);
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
            this.DynamicVars.Values
                .OfType<RaiseDynamicVar>()
                .First()
                .BaseValue,
            this.Owner.Creature,
            this
        );
        ForsakenUIHelper.Refresh(this.Owner);
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        var raise = this.DynamicVars.Values
            .OfType<RaiseDynamicVar>()
            .First();

        raise.UpgradeValueBy(2);
    }
}