using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenHeartStrikeCard : ForsakenModCard
{
    public ForsakenHeartStrikeCard()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    // ------------------
    // HOVER
    // ------------------
    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            yield return HoverTipFactory.FromPower<VulnerablePower>();
        }
    }
    protected override HashSet<CardTag> CanonicalTags
    {
        get => new HashSet<CardTag>()
        {
            CardTag.Strike
        };
    }

    // ------------------
    // VARS
    // ------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(6, ValueProp.Move);
            yield return new HealVar(2);
            yield return new PowerVar<VulnerablePower>(2);
        }
    }

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var target = play.Target;
        if (target == null)
            return;

        // DAMAGE
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(target)
            .Execute(ctx);

        // HEAL
        await CreatureCmd.Heal(
            this.Owner.Creature,
            this.DynamicVars.Heal.IntValue
        );

        // VULNERABLE
        await PowerCmd.Apply<VulnerablePower>(
            target,
            this.DynamicVars.Vulnerable.BaseValue,
            this.Owner.Creature,
            this
        );
        {
            if (play.Target == null)
                return;

            await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .Targeting(play.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(ctx);
        }
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(3);
        this.DynamicVars.Vulnerable.UpgradeValueBy(1);
    }
}