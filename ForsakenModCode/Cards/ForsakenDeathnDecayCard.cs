using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenDeathnDecayCard : ForsakenModCard
{
    public ForsakenDeathnDecayCard()
        : base(
            3,
            CardType.Attack,
            CardRarity.Rare,
            TargetType.AllEnemies)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(8M, ValueProp.Move);
            yield return new DynamicVar("Empower", 5);
        }
    }

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var combat = this.CombatState;
        if (combat == null)
            return;

        int empower = this.DynamicVars["Empower"].IntValue;

        int totalCost = await DiscardValueHelper.DiscardAndSum(
            ctx,
            this.Owner,
            empower,
            this);

        int damage =
            this.DynamicVars.Damage.IntValue +
            totalCost;

        foreach (var enemy in combat.HittableEnemies.ToList())
        {
            await CreatureCmd.Damage(
                ctx,
                enemy,
                damage,
                ValueProp.Move,
                this.Owner.Creature,
                this);
        }
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(4M);
        this.DynamicVars["Empower"].UpgradeValueBy(2);
    }
}