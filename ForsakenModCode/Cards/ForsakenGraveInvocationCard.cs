using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenGraveInvocationCard
    : ForsakenModCard
{
    public
        ForsakenGraveInvocationCard()
        : base(
            1,
            CardType.Power,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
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

        await CreatureCmd
            .TriggerAnim(
                creature,
                "Cast",
                this.Owner
                    .Character
                    .CastAnimDelay
            );

        // ------------------
        // PLAGUE TIER
        // 1 = normal
        // 2 = upgraded
        // ------------------
        int plagueTier =
            this.IsUpgraded
                ? 2
                : 1;

        await PowerCmd
            .Apply<
                ForsakenGraveInvocationPower>(
                creature,
                plagueTier,
                creature,
                this
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
    }
}