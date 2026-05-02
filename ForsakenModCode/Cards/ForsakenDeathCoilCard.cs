using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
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
            yield return new DamageVar(4, ValueProp.Move);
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

        // ----------------------------------
        // Double Plague powers
        // ----------------------------------
        var powers = target.Powers?.ToList();
        if (powers == null || powers.Count == 0)
            return;

        foreach (var power in powers)
        {
            if (power is PlaguePower plague)
            {
                int amount = plague.Amount;

                if (amount <= 0)
                    continue;

                await PowerCmd.Apply(
                    plague,   // ✔ pass the instance
                    target,
                    amount,
                    this.Owner?.Creature,
                    this
                );
            }
        }
    }

    // -------------------------------------------------
    // RETURN TO HAND LOGIC
    // -------------------------------------------------
    public override async Task AfterCardPlayedLate(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        // Must be same owner
        if (play.Card.Owner != this.Owner)
            return;

        // Must be attack
        if (play.Card.Type != CardType.Attack)
            return;

        // Must cost 2+
        if (play.Resources.EnergyValue < 2)
            return;

        // Must currently be in discard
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