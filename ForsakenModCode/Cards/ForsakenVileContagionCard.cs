using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenVileContagionCard : ForsakenModCard
{
    private const int BaseTriggers = 2;
    private const int UpgradeTriggers = 3;

    public ForsakenVileContagionCard()
        : base(
            2,
            CardType.Power,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        int triggers = this.IsUpgraded
            ? UpgradeTriggers
            : BaseTriggers;

        await PowerCmd.Apply<ForsakenVileContagionPower>(
            this.Owner.Creature,
            triggers,
            this.Owner.Creature,
            this
        );
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        // No direct stat change needed
        // Amount scaling handled in OnPlay
    }
}