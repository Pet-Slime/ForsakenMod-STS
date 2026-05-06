using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace ForsakenMod.ForsakenModCode.Cards;

[Pool(typeof(TokenCardPool))]
public sealed class ForsakenBloodPlagueCard : PlagueCard
{
    private const int Damage = 2;
    private const int UpgradeDamage = 1;

    private const int Heal = 1;
    private const int UpgradeHeal = 1;

    public ForsakenBloodPlagueCard()
        : base(
            cost: 2,
            type: CardType.Skill,
            rarity: CardRarity.Token,
            target: TargetType.AllEnemies)
    {
    }
    protected override HashSet<CardTag> CanonicalTags
    {
        get
        {
            return new HashSet<CardTag>
            {
                ForsakenTags.Blood
            };
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(Damage, ValueProp.Move);
            yield return new HealVar(Heal);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var combat = this.CombatState;
        if (combat == null)
            return;

    
        await CreatureCmd.Damage(
            new BlockingPlayerChoiceContext(),
            combat.HittableEnemies,
            this.DynamicVars.Damage.BaseValue,
            ValueProp.Unpowered,
            this.Owner.Creature,
            null
        );


        await CreatureCmd.Heal(
            this.Owner.Creature,
            this.DynamicVars.Heal.IntValue
        );
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
        this.DynamicVars.Heal.UpgradeValueBy(UpgradeHeal);
    }
}