using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenBloodPlagueCard : PlagueCard
{
    private const int Damage = 2;
    private const int UpgradeDamage = 1;

    private const int Heal = 1;
    private const int UpgradeHeal = 1;

    private const int Draw = 1;

    public ForsakenBloodPlagueCard()
        : base(
            cost: 2,
            type: CardType.Skill,
            rarity: CardRarity.Token,
            target: TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(Damage, ValueProp.Move);
            yield return new HealVar(Heal);
            yield return new CardsVar(1);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        var combat = this.CombatState;
        if (combat == null)
            return;

        foreach (var enemy in combat.HittableEnemies)
        {
            await CreatureCmd.Damage(
                ctx,
                enemy,
                this.DynamicVars.Damage,
                this.Owner.Creature,
                this);
        }

        await CreatureCmd.Heal(
            this.Owner.Creature,
            this.DynamicVars.Heal.BaseValue);

        await CardPileCmd.Draw(
            ctx,
            this.DynamicVars.Cards.BaseValue,
            this.Owner);
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
        this.DynamicVars.Heal.UpgradeValueBy(UpgradeHeal);
    }
}