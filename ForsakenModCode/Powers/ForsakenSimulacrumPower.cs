using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Powers;


public sealed class
    ForsakenSimulacrumPower
    : ForsakenModPower
{
    private bool
        IsGenerating;

    public override
        PowerType Type
        => PowerType.Buff;

    public override
        PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // CARD CREATED
    // -------------------------------------------------
    public override async Task
        AfterCardGeneratedForCombat(
            CardModel card,
            bool addedByPlayer)
    {
        // ------------------
        // NEED PLAYER
        // ------------------
        var player =
            this.Owner
                .Player;

        if (
            player == null
        )
        {
            return;
        }

        // ------------------
        // PLAYER GENERATED
        // ONLY
        // ------------------
        if (
            !addedByPlayer
        )
        {
            return;
        }

        // ------------------
        // OWNER ONLY
        // ------------------
        if (
            card.Owner
            != player
        )
        {
            return;
        }

        // ------------------
        // RECURSION GUARD
        // ------------------
        if (
            IsGenerating
        )
        {
            return;
        }

        try
        {
            IsGenerating =
                true;

            this.Flash();

            // ------------------
            // CREATE COPY
            // ------------------
            var copy =
                card
                    .CreateClone();

            await CardPileCmd
                .AddGeneratedCardToCombat(
                    copy,
                    PileType
                        .Draw,
                    addedByPlayer:
                        false
                );
        }
        finally
        {
            IsGenerating =
                false;
        }
    }
}