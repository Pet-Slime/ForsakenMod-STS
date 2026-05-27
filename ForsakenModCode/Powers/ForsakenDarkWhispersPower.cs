using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Powers;


public sealed class
    ForsakenDarkWhispersPower
    : ForsakenModPower
{
    public override
        PowerType Type
        => PowerType.Buff;

    public override
        PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // CARD DISCARDED
    // -------------------------------------------------
    public async Task
        OnCardDiscarded(
            PlayerChoiceContext ctx,
            CardModel card)
    {
        if (
            !card.Keywords.Contains(
                ForsakenKeywords
                    .Virulent
            )
        )
        {
            return;
        }

        // Must still exist in discard
        if (
            card.Pile?.Type
            !=
            PileType.Discard
        )
        {
            return;
        }

        this.Flash();

        await CardCmd
            .AutoPlay(
                new ThrowingPlayerChoiceContext(),
                card,
                null
            );
    }

    // -------------------------------------------------
    // REMOVE END OF TURN
    // -------------------------------------------------
    public async Task
        OnTurnEnd(
            CombatSide side)
    {
        if (
            side
            !=
            CombatSide.Player
        )
        {
            return;
        }

        await PowerCmd
            .Remove(
                this
            );
    }
    
}