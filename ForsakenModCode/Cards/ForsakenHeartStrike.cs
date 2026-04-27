using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenHeartStrikeCard : ForsakenModCard
{
    private const int Damage = 8;
    private const int UpgradeDamage = 4;

    private const int HealAmount = 1;
    private const int UpgradeHealAmount = 2;

    public ForsakenHeartStrikeCard()
        : base(
            1,
            CardType.Attack,
            CardRarity.Common,
            TargetType.AnyEnemy)
    {
    }

    protected override HashSet<CardTag> CanonicalTags
    {
        get => new HashSet<CardTag>()
        {
            CardTag.Strike
        };
    }

    private int CurrentHeal =>
        this.IsUpgraded
            ? UpgradeHealAmount
            : HealAmount;

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(Damage, ValueProp.Move);
        }
    }

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);

        await CreatureCmd.Heal(
            this.Owner.Creature,
            CurrentHeal);

        await CreatureCmd.Damage(
            ctx,
            play.Target,
            this.DynamicVars.Damage,
            this.Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
    }
}