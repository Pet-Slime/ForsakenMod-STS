using ForsakenMod.ForsakenModCode.DynamicVars;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.ValueProps;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenPutridChorusCard()
    : ForsakenModCard(1, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(9, ValueProp.Move), new RaiseDynamicVar(5), new DynamicVar("Summons", 2)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [ForsakenKeywords.Raise];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.Ghoul];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target)
            return;

        await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play).Targeting(target).WithHitFx("vfx/vfx_attack_slash").Execute(context);

        for (int i = 0; i < DynamicVars["Summons"].IntValue && !CombatManager.Instance.IsOverOrEnding; i++)
            await RaiseHelper.Raise(Owner.Creature, context, DynamicVars[RaiseDynamicVar.Key].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars["Summons"].UpgradeValueBy(1);
}
