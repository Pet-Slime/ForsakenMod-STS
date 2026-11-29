using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Models.Powers;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenBlackDeathCard()
    : ForsakenModCard(3, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies), IDiscardExitCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new PowerVar<NecroticPlaguePower>(3), new PowerVar<PoisonPower>(3),
         new PowerVar<VulnerablePower>(3), new PowerVar<WeakPower>(3)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<NecroticPlaguePower>(), HoverTipFactory.FromPower<PoisonPower>(),
         HoverTipFactory.FromPower<VulnerablePower>(), HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (CombatState is not { } combat)
            return;

        var source = Owner.Creature;
        foreach (var enemy in combat.HittableEnemies.ToArray())
        {
            if (CombatManager.Instance.IsOverOrEnding || source.IsDead)
                break;
            if (!enemy.IsAlive || enemy.CombatState != combat)
                continue;
            await PowerCmd.Apply<NecroticPlaguePower>(context, enemy, DynamicVars["NecroticPlaguePower"].IntValue, source, this);
            if (enemy.IsAlive && enemy.CombatState == combat)
                await PowerCmd.Apply<PoisonPower>(context, enemy, DynamicVars.Poison.IntValue, source, this);
        }
    }

    async Task IDiscardExitCard.OnDiscardExit()
    {
        if (CombatState is not { } combat)
            return;

        var source = Owner.Creature;
        var context = ForsakenChoiceContext.ForOwner(Owner);
        foreach (var enemy in combat.HittableEnemies.ToArray())
        {
            if (CombatManager.Instance.IsOverOrEnding || source.IsDead)
                break;
            if (!enemy.IsAlive || enemy.CombatState != combat)
                continue;
            await PowerCmd.Apply<VulnerablePower>(context, enemy, DynamicVars.Vulnerable.IntValue, source, this);
            if (enemy.IsAlive && enemy.CombatState == combat)
                await PowerCmd.Apply<WeakPower>(context, enemy, DynamicVars.Weak.IntValue, source, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["NecroticPlaguePower"].UpgradeValueBy(3);
        DynamicVars.Poison.UpgradeValueBy(3);
    }
}
