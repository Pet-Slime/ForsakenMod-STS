using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Cards;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenGraveInvocationPower
    : ForsakenModPower
{
    // -------------------------------------------------
    // POWER TYPE
    // -------------------------------------------------
    public override PowerType
        Type
        => PowerType.Buff;

    public override PowerStackType
        StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // AFTER CARD DISCARDED
    // -------------------------------------------------
    public override async Task
        AfterCardDiscarded(
            PlayerChoiceContext ctx,
            CardModel card)
    {
        // ------------------
        // OWNER CHECK
        // ------------------
        if (
            card.Owner
            != this.Owner.Player
        )
        {
            return;
        }

        // ------------------
        // TURN CHECK
        // (matches Tingsha)
        // ------------------
        if (
            this.Owner.Side
            != this.Owner
                .CombatState
                .CurrentSide
        )
        {
            return;
        }

        var combat =
            this.CombatState;

        if (
            combat
            == null
        )
        {
            return;
        }

        this.Flash();

        // ------------------
        // CREATE PLAGUE
        // ------------------
        var plague =
            combat.CreateCard<
                ForsakenUndeathPlagueCard>(
                this.Owner.Player
            ); 
        // ------------------
        // UPGRADE VERSION
        // ------------------
        if (
            this.Amount
            >= 2
        )
        {
            plague
                .UpgradeInternal();

            plague
                .FinalizeUpgradeInternal();
        }

        CardCmd
            .PreviewCardPileAdd(
                await CardPileCmd
                    .AddGeneratedCardToCombat(
                        plague,
                        PileType.Hand,
                        true
                    )
            );
    }
}