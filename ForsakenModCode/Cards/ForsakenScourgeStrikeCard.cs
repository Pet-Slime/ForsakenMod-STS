using MegaCrit.Sts2.Core.Commands.Builders;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenScourgeStrikeCard()
    : ForsakenModCard(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [ForsakenKeywords.Empower];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DynamicVar("Empower", 2), new DamageVar(9, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target)
            return;

        int hitCount = await DiscardValueHelper.DiscardAndSum(context, Owner, DynamicVars["Empower"].IntValue, this);
        if (hitCount > 0 && target.IsAlive && Owner.Creature.IsAlive && !CombatManager.Instance.IsOverOrEnding)
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).WithHitCount(hitCount).FromCard(this, play)
                .Targeting(target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Empower"].UpgradeValueBy(1);
        DynamicVars.Damage.UpgradeValueBy(1);
    }
}
