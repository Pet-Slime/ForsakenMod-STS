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

public sealed class ForsakenLeechingStrikeCard()
    : ForsakenModCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike, ForsakenTags.Blood];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.BloodCards];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move), new HealVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target is not { IsAlive: true } target)
            return;

        var attack = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, play).Targeting(target).WithHitFx("vfx/vfx_attack_slash").Execute(context);
        var results = attack.Results.SelectMany(hit => hit).ToArray();
        if (Owner.Creature.IsAlive && results.All(result => result.BlockedDamage == 0)
            && results.Any(result => result.UnblockedDamage > 0))
            await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.IntValue);
    }

    protected override void OnUpgrade() => DynamicVars.Heal.UpgradeValueBy(1);
}
