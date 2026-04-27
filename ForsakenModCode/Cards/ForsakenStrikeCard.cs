using HermitMod.Utility;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace ForsakenMod.ForsakenModCode.Cards;


public class ForsakenStrikeCard : ForsakenModCard
{
    private const int Damage = 6;
    private const int UpgradeDamage = 3;
    private int _maxUpgradeLevel = 1;

    public ForsakenStrikeCard()
        : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
    }

    public override int MaxUpgradeLevel => this._maxUpgradeLevel;

    public void SetMaxUpgradeLevel(int level) => this._maxUpgradeLevel = level;

    protected override HashSet<CardTag> CanonicalTags
    {
        get => new HashSet<CardTag>()
        {
            CardTag.Strike
        };
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(Damage, ValueProp.Move);
        }
    }
    protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(3M);
}