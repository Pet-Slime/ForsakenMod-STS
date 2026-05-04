using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenFesteringStrikeCard : ForsakenModCard
{
    private const int BaseDamage = 12;
    private const int UpgradeDamage = 4;

    private const int BasePlague = 6;
    private const int UpgradePlague = 3; // diff, not total

    public ForsakenFesteringStrikeCard()
        : base(
            2,
            CardType.Attack,
            CardRarity.Uncommon,
            TargetType.AnyEnemy)
    {
    }

    // ------------------
    // TAGS
    // ------------------
    protected override HashSet<CardTag> CanonicalTags =>
        new()
        {
            CardTag.Strike
        };

    // ------------------
    // VARIABLES
    // ------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(BaseDamage, ValueProp.Move);
            yield return new DynamicVar("Plague", BasePlague);
        }
    }

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        var target = play.Target;

        // ------------------
        // DAMAGE
        // ------------------
        await CreatureCmd.Damage(
            ctx,
            target,
            this.DynamicVars.Damage,
            this.Owner.Creature,
            this);

        // ------------------
        // APPLY PLAGUE
        // ------------------
        await PowerCmd.Apply<NecroticPlaguePower>(
            target,
            this.DynamicVars["Plague"].IntValue,
            this.Owner.Creature,
            this);

        // ------------------
        // DOUBLE ALL PLAGUES
        // ------------------
        var powers = target.Powers.ToList();

        foreach (var power in powers)
        {
            if (power is PlaguePower plague)
            {
                int amount = plague.Amount;

                if (amount <= 0)
                    continue;

                await PowerCmd.Apply(
                    plague,
                    target,
                    amount,
                    this.Owner.Creature,
                    this
                );
            }
        }
        {
            if (play.Target == null)
                return;

            await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .Targeting(play.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(ctx);
        }
    }


    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
        this.DynamicVars["Plague"].UpgradeValueBy(UpgradePlague);
    }
}