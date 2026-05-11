using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenGraveInvocationCard
    : ForsakenModCard
{
    private const int BaseRaise = 4;
    private const int UpgradeRaise = 2;

    public ForsakenGraveInvocationCard()
        : base(
            1,
            CardType.Power,
            CardRarity.Uncommon,
            TargetType.Self)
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
            yield return new PowerVar<
                ForsakenGraveInvocationPower>(
                BaseRaise
            );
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

        await PowerCmd.Apply<
            ForsakenGraveInvocationPower>(
            this.Owner.Creature,
            this.DynamicVars[
                nameof(
                    ForsakenGraveInvocationPower
                )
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
        this.DynamicVars[
            nameof(
                ForsakenGraveInvocationPower
            )
        ].UpgradeValueBy(
            UpgradeRaise
        );
    }
}