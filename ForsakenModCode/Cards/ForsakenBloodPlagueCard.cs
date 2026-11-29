
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace ForsakenMod.ForsakenModCode.Cards;

[Pool(typeof(StatusCardPool))]
public sealed class
    ForsakenBloodPlagueCard
    : PlagueCard
{
    private const int
        Damage =
            2;

    private const int
        UpgradeDamage =
            1;

    private const int
        Heal =
            1;

    private const int
        UpgradeHeal =
            1;

    private const ValueProp
        DamageProps =
            ValueProp.Move
            |
            ValueProp.Unpowered;

    public
        ForsakenBloodPlagueCard()
        : base(
            cost: 2,
            target: TargetType.AllEnemies)
    {
    }

    // -------------------------------------------------
    // TAGS
    // -------------------------------------------------
    protected override HashSet<CardTag> CanonicalTags => [.. base.CanonicalTags, ForsakenTags.Blood];

    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new DamageVar(
                    Damage,
                    DamageProps
                );

            yield return
                new HealVar(
                    Heal
                );
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (CombatState is not { } combat || Owner?.Creature is not { } creature)
            return;

        await CreatureCmd.Heal(creature, DynamicVars.Heal.IntValue);

        if (creature.IsAlive && creature.CombatState == combat && !CombatManager.Instance.IsOverOrEnding)
            await CreatureCmd.Damage(ctx, combat.HittableEnemies, DynamicVars.Damage.BaseValue,
                DamageProps, creature, this, play);
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars
            .Damage
            .UpgradeValueBy(
                UpgradeDamage
            );

        this
            .DynamicVars
            .Heal
            .UpgradeValueBy(
                UpgradeHeal
            );
    }
}