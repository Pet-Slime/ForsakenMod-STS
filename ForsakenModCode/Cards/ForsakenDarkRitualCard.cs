using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenDarkRitualCard
    : ForsakenModCard
{
    private const int
        RaiseAmount =
            4;

    private const int
        SlotGain =
            1;

    public
        ForsakenDarkRitualCard()
        : base(
            cost: 1,
            type: CardType.Power,
            rarity: CardRarity.Rare,
            target: TargetType.Self)
    {
    }

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new PowerVar<
                    ForsakenRaisePower>(
                    RaiseAmount
                );
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        var creature =
            this.Owner
                ?.Creature;

        if (
            creature
            == null
        )
        {
            return;
        }

        // ------------------
        // GAIN SLOT
        // ------------------
        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        queue.AddCapacity(
            SlotGain
        );

        // ------------------
        // APPLY RAISE
        // ------------------
        await PowerCmd.Apply<
            ForsakenRaisePower>(
            creature,
            this.DynamicVars[
                nameof(
                    ForsakenRaisePower
                )
            ].BaseValue,
            creature,
            this
        );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars[
                nameof(
                    ForsakenRaisePower
                )
            ]
            .UpgradeValueBy(
                2
            );
    }
}