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
    // Empower cap:
    // Base = discard up to 5 cards
    // Upgrade = discard up to 7 cards
    private int _empowerCount = 5;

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

            yield return new DynamicVar("Empower", _empowerCount);
        }
    }

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var combat = this.CombatState;
        if (combat == null)
            return;

        // Discard up to X cards and sum their costs
        int totalCost = await DiscardValueHelper.DiscardAndSum(
            ctx,
            this.Owner,
            _empowerCount,
            this);

        // Final damage = base + discarded total cost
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
        // Base damage 8 -> 12
        this.DynamicVars.Damage.UpgradeValueBy(4M);

        // Empower 5 -> 7
        _empowerCount = 7;
    }
}