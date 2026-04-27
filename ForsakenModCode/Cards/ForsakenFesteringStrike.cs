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
    private const int Damage = 12;
    private const int UpgradeDamage = 4;

    private const int PlagueAmount = 3;
    private const int UpgradePlagueAmount = 5;

    public ForsakenFesteringStrikeCard()
        : base(
            2,
            CardType.Attack,
            CardRarity.Uncommon,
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
    private int CurrentPlague =>
        this.IsUpgraded ? UpgradePlagueAmount : PlagueAmount;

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

        await CreatureCmd.Damage(
            ctx,
            play.Target,
            this.DynamicVars.Damage,
            this.Owner.Creature,
            this);

        await PowerCmd.Apply<NecroticPlaguePower>(
            play.Target,
            CurrentPlague,
            this.Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
    }
}