using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenMeatWagonPower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    // ------------------
    // AFTER CARD PLAYED
    // ------------------
    public override async Task AfterCardPlayed(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var card = play.Card;

        // must be our owner
        if (card.Owner?.Creature != this.Owner)
            return;

        // must be a Raise card
        if (!card.Keywords.Contains(ForsakenKeywords.Raise))
            return;

        // ------------------
        // GET RAISE VALUE (DynamicVar)
        // ------------------
        if (!card.DynamicVars.TryGetValue("Raise", out var raiseVar))
            return;

        int amount = raiseVar.IntValue;

        if (amount <= 0)
            return;

        await CreatureCmd.GainBlock(
            this.Owner,
            (decimal)amount,
            ValueProp.Unpowered,
            null,
            true
        );
    }
}