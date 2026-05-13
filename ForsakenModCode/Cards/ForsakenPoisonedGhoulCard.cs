using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenPoisonedGhoulCard
    : ForsakenModCard
{
    public
        ForsakenPoisonedGhoulCard()
        : base(
            0,
            CardType.Skill,
            CardRarity.Common,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override
        async Task OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        var creature =
            this.Owner
                ?.Creature;

        if (
            creature == null
        )
        {
            return;
        }

        var queue =
            GhoulComponent
                .Get(
                    creature
                );

        if (
            queue == null
        )
        {
            return;
        }

        queue
            .SetModeForAll(
                GhoulMode
                    .Poisoned
            );

        await Task
            .CompletedTask;
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override
        void OnUpgrade()
    {
    }
}