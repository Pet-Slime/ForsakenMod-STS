using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Powers;


public sealed class ForsakenGraveInvocationPower
    : ForsakenModPower
{
    // -------------------------------------------------
    // POWER TYPE
    // -------------------------------------------------
    public override PowerType Type
        => PowerType.Buff;

    public override PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // AFTER CARD PLAYED
    // -------------------------------------------------
    public override async Task AfterCardPlayed(
        PlayerChoiceContext ctx,
        CardPlay cardPlay)
    {
        // ------------------
        // OWNER CHECK
        // ------------------
        if (
            cardPlay.Card.Owner?.Creature
            != this.Owner
        )
        {
            return;
        }

        // ------------------
        // POWER CHECK
        // ------------------
        if (
            cardPlay.Card.Type
            != CardType.Power
        )
        {
            return;
        }

        this.Flash();

        // ------------------
        // RAISE
        // ------------------
        int raiseAmount =
            RaiseHelper.GetModifiedRaise(
                this.Owner,
                this.Amount
            );

        var queue =
            GhoulComponent.GetOrCreate(
                this.Owner
            );

        await queue.Channel(
            new GhoulModel(
                raiseAmount
            ),
            ctx
        );
    }
}