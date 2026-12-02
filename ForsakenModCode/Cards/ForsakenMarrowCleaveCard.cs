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

public sealed class ForsakenMarrowCleaveCard()
    : ForsakenModCard(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies), IDiscardExitCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(5, ValueProp.Move), new BlockVar(3, ValueProp.Unpowered)];
    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (CombatState is { } combat && combat.HittableEnemies.Any())
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play)
                .TargetingAllOpponents(combat).WithHitFx("vfx/vfx_attack_slash").Execute(context);
    }

    async Task IDiscardExitCard.OnDiscardExit()
        => await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block.BaseValue, ValueProp.Unpowered, null);

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2);
}
