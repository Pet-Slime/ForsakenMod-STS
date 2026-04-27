using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenObliterateCard : ForsakenModCard
{
    public ForsakenObliterateCard()
        : base(
            15,
            CardType.Attack,
            CardRarity.Uncommon,
            TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            return new DynamicVar[]
            {
                new DamageVar(27M, ValueProp.Move)
            };
        }
    }

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(play.Target!)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(ctx);
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(6M); // 27 -> 35
    }

    private void RefreshCost()
    {
        if (this.Owner == null!)
            return;

        int discardCount =
            PileType.Discard
            .GetPile(this.Owner)
            .Cards
            .Count();

        int newCost = 15 - discardCount;

        if (newCost < 0)
            newCost = 0;

        this.EnergyCost.SetCustomBaseCost(newCost);
    }

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card == this)
            RefreshCost();

        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        RefreshCost();
        return Task.CompletedTask;
    }

    public override Task AfterCardDiscarded(
        PlayerChoiceContext ctx,
        CardModel card)
    {
        RefreshCost();
        return Task.CompletedTask;
    }
}