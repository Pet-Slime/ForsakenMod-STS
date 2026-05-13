using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class EbonPlaguePower : PlaguePower
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public EbonPlaguePower() : base()
    {
    }
    

    public override async Task BeforeDamageReceived(
        PlayerChoiceContext ctx,
        Creature target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        // Must be the plagued creature taking damage
        if (
            target
            !=
            this.Owner
        )
        {
            return;
        }

        // Need a player attacker
        if (
            dealer?.Player
            == null
        )
        {
            return;
        }

        // -----------------------------
        // MUST COME FROM A CARD
        // Prevent plague/passive damage
        // -----------------------------
        if (
            cardSource
            == null
        )
        {
            return;
        }

        // Need real incoming damage
        if (
            amount
            <= 0
        )
        {
            return;
        }

        // Need stacks
        if (
            this.Amount
            <= 0
        )
        {
            return;
        }

        this.Flash();

        await CardPileCmd
            .Draw(
                ctx,
                1,
                dealer.Player
            );

        // Consume 1 stack
        this.SetAmount(
            this.Amount
            - 1
        );

        if (
            this.Amount
            <= 0
        )
        {
            await PowerCmd
                .Remove(
                    this
                );
        }
    }