using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class
    PlagueTriggerHelper
{
    public static async Task
        SpreadFromTarget(
            Creature source,
            Creature applier,
            CardModel cardSource)
    {
        var combat =
            source.CombatState;

        if (
            combat == null
        )
        {
            return;
        }

        var plaguePowers =
            source.Powers
                .Where(
                    p => p is PlaguePower
                )
                .ToList();

        if (
            plaguePowers.Count
            == 0
        )
        {
            return;
        }

        var enemies =
            combat.Enemies
                .Where(
                    e =>
                        e != source
                        &&
                        e.IsAlive
                )
                .ToList();

        foreach (
            var enemy
            in enemies
        )
        {
            foreach (
                var plague
                in plaguePowers
            )
            {
                var copy =
                    ModelDb
                        .GetById<PowerModel>(
                            plague.Id
                        )
                        .ToMutable();

                await PowerCmd
                    .Apply(
                        new ThrowingPlayerChoiceContext(),
                        copy,
                        enemy,
                        plague.Amount,
                        applier,
                        cardSource
                    );
            }
        }
    }

    public static async Task
        TriggerAll(
            PlayerChoiceContext ctx,
            ICombatState combat,
            Creature applier,
            CardModel cardSource)
    {
        int ebonCount =
            0;

        foreach (
            var enemy
            in combat.Enemies
                .Where(
                    e => e.IsAlive
                )
        )
        {
            var necro =
                enemy.GetPower<
                    NecroticPlaguePower>();

            if (
                necro != null
                &&
                necro.Amount > 0
            )
            {
                await CreatureCmd
                    .Damage(
                        ctx,
                        enemy,
                        necro.Amount,
                        ValueProp.Unpowered,
                        applier,
                        cardSource,
                        cardPlay: null
                    );
            }

            var ebon =
                enemy.GetPower<
                    EbonPlaguePower>();

            if (
                ebon != null
                &&
                ebon.Amount > 0
            )
            {
                ebonCount++;
            }
        }

        if (
            ebonCount > 0
        )
        {
            await CardPileCmd
                .Draw(
                    ctx,
                    ebonCount,
                    cardSource.Owner
                );
        }
    }

    public static async Task
        SpreadAndTrigger(
            PlayerChoiceContext ctx,
            Creature source,
            Creature applier,
            CardModel cardSource)
    {
        var combat =
            source.CombatState;

        if (
            combat == null
        )
        {
            return;
        }

        await SpreadFromTarget(
            source,
            applier,
            cardSource
        );

        await TriggerAll(
            ctx,
            combat,
            applier,
            cardSource
        );
    }
}