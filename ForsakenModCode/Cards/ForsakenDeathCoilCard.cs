using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenDeathCoilCard : ForsakenModCard
{
    public ForsakenDeathCoilCard()
        : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    // -------------------------------------------------
    // DAMAGE
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(6, ValueProp.Move);
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        if (play.Target == null)
            return;

        var target = play.Target;

        // ----------------------------------
        // Deal damage
        // ----------------------------------
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(target)
            .WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3")
            .Execute(ctx);
    }

    // -------------------------------------------------
    // RETURN TO HAND LOGIC
    // -------------------------------------------------
    public override async Task AfterCardPlayedLate(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        if (play.Card.Owner != this.Owner)
            return;

        if (play.Card.Type != CardType.Attack)
            return;

        if (play.Resources.EnergyValue < 2)
            return;

        if (this.Pile?.Type != PileType.Discard)
            return;

        await CardPileCmd.Add(this, PileType.Hand);
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(2);
    }
}