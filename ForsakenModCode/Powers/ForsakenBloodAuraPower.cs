using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;
using BaseLib.Abstracts;

namespace ForsakenMod.ForsakenModCode.Powers;



public sealed class ForsakenBloodAuraPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterCardPlayed(
        PlayerChoiceContext ctx,
        CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner?.Creature != this.Owner)
            return;

        if (!cardPlay.Card.Tags.Contains(CardTag.Strike))
            return;

        this.Flash();

        await CreatureCmd.GainBlock(
            this.Owner,
            (decimal)this.Amount,
            MegaCrit.Sts2.Core.ValueProps.ValueProp.Unpowered,
            cardPlay);
    }
}