using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenHeartStrikeCard : ForsakenModCard
{
    public ForsakenHeartStrikeCard()
        : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    // ------------------
    // TAGS
    // ------------------
    protected override HashSet<CardTag> CanonicalTags =>
        new()
        {
            CardTag.Strike,
        };

    // ------------------
    // VARS
    // ------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(12, ValueProp.Move);
            yield return new HealVar(3);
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
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(3);
        this.DynamicVars.Heal.UpgradeValueBy(1);
    }
}