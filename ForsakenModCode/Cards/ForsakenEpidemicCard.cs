using ForsakenMod.ForsakenModCode.Powers;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenEpidemicCard()
    : ForsakenModCard(0, CardType.Skill, CardRarity.Common, TargetType.AllEnemies)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [ForsakenKeywords.Empower];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Empower", 1), new PowerVar<NecroticPlaguePower>(1), new PowerVar<EbonPlaguePower>(1)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => ForsakenHoverTips.PlagueDebuffs;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        int discardValue = await DiscardValueHelper.DiscardAndSum(context, Owner, DynamicVars["Empower"].IntValue, this);
        if (CombatState is not { } combat)
            return;

        int necroticStacks = discardValue + DynamicVars["NecroticPlaguePower"].IntValue;
        var source = Owner.Creature;
        foreach (var enemy in combat.HittableEnemies.ToArray())
        {
            if (CombatManager.Instance.IsOverOrEnding || source.IsDead)
                break;
            if (!enemy.IsAlive || enemy.CombatState != combat)
                continue;
            await PowerCmd.Apply<NecroticPlaguePower>(context, enemy, necroticStacks, source, this);
            if (enemy.IsAlive && enemy.CombatState == combat)
                await PowerCmd.Apply<EbonPlaguePower>(context, enemy, DynamicVars["EbonPlaguePower"].IntValue, source, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Empower"].UpgradeValueBy(1);
        DynamicVars["NecroticPlaguePower"].UpgradeValueBy(1);
    }
}
