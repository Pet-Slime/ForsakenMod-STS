using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Extensions;
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenSummonGhoulCard
    : ForsakenModCard
{
    private const int BaseRaise = 4;
    private const int UpgradeRaise = 2;

    public ForsakenSummonGhoulCard()
        : base(
            cost: 2,
            type: CardType.Skill,
            rarity: CardRarity.Uncommon,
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
            yield return new RaiseDynamicVar(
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
        var creature =
            this.Owner?.Creature;

        if (creature == null)
            return;

        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        // -------------------------------------------------
        // RAISE VALUE
        // -------------------------------------------------
        int raiseAmount =
            RaiseHelper
            .GetModifiedRaise(
                creature,
                this.DynamicVars
                    .Raise()
                    .IntValue
            );

        // -------------------------------------------------
        // FILL EMPTY SLOTS
        // -------------------------------------------------
        int openSlots =
            queue.Capacity
            - queue.Ghouls.Count;

        for (
            int i = 0;
            i < openSlots;
            i++
        )
        {
            await queue.Channel(
                new GhoulModel(
                    raiseAmount
                ),
                ctx
            );
        }

        // -------------------------------------------------
        // BUFF ALL ACTIVE GHOULS
        // -------------------------------------------------
        queue.AddStacksToAll(
            raiseAmount
        );
    }

    // -------------------------------------------------
    // RED GLOW IF FULL
    // -------------------------------------------------
    protected override bool
        ShouldGlowRedInternal
    {
        get
        {
            var creature =
                this.Owner?.Creature;

            if (creature == null)
                return false;

            var queue =
                GhoulComponent.Get(
                    creature
                );

            if (queue == null)
                return false;

            return queue.Ghouls.Count
                >= queue.Capacity;
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars
            .Raise()
            .UpgradeValueBy(
                UpgradeRaise
            );
    }
}