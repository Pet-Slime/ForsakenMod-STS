using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Relics;


public sealed class ForsakenUndeathRuneRelic : ForsakenModRelic
{
    private const int RaiseAmount = 4;

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    // -------------------------------------------------
    // TURN START
    // -------------------------------------------------
    public override async Task AfterSideTurnStart(
        CombatSide side,
        CombatState combatState)
    {
        if (side != CombatSide.Player)
            return;

        if (this.Owner == null)
            return;

        this.Flash();

        await RaiseHelper.ApplyRaise(
            new ThrowingPlayerChoiceContext(),
            this.Owner.Creature,
            RaiseAmount
        );
    }
}