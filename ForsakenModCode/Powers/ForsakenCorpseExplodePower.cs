using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class
    ForsakenCorpseExplodePower
    : ForsakenModPower
{
    public override
        PowerType Type
        => PowerType.Buff;

    public override
        PowerStackType StackType
        => PowerStackType.Counter;

    // -------------------------------------------------
    // GHOUL DIED
    // -------------------------------------------------
    public async Task
        OnGhoulDeath(
            PlayerChoiceContext ctx)
    {
        var owner =
            this.Owner;

        var combat =
            owner
                ?.CombatState;

        if (
            owner == null
            ||
            combat == null
        )
        {
            return;
        }

        var enemies =
            combat
                .HittableEnemies
                .Where(
                    e =>
                        e.IsAlive
                )
                .ToList();

        if (
            enemies.Count
            == 0
        )
        {
            return;
        }

        this.Flash();

        await CreatureCmd
            .Damage(
                new ThrowingPlayerChoiceContext(),
                enemies,
                this.Amount,
                ValueProp.Move
                |
                ValueProp.Unpowered,
                owner,
                null
            );
    }
}