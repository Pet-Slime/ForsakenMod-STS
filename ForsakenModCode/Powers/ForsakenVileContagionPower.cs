using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Commands;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenVileContagionPower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    private int _triggersThisTurn = 0;

    private int MaxTriggers => this.Amount; // 2 base, 3 upgraded

    // ------------------
    // RESET EACH TURN
    // ------------------
    public override Task AfterEnergyResetLate(MegaCrit.Sts2.Core.Entities.Players.Player player)
    {
        if (player == this.Owner.Player)
            _triggersThisTurn = 0;

        return Task.CompletedTask;
    }

    // ------------------
    // AFTER CARD DRAWN
    // ------------------
    public override async Task AfterCardDrawn(
        PlayerChoiceContext ctx,
        CardModel card,
        bool fromHandDraw)
    {
        if (card.Owner?.Creature != this.Owner)
            return;

        if (_triggersThisTurn >= MaxTriggers)
            return;

        if (!VirulentTrackerHelper.TriggeredThisDraw)
            return;

        _triggersThisTurn++;

        // Alignment-style energy gain
        await PlayerCmd.GainEnergy(
            1,
            this.Owner.Player
        );
    }
}