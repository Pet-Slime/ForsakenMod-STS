using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenObliterateCard : ForsakenModCard
{
    private const int BaseCost = 15;

    public ForsakenObliterateCard()
        : base(
            BaseCost,
            CardType.Attack,
            CardRarity.Uncommon,
            TargetType.AnyEnemy)
    {
    }

    // -----------------------------
    // DAMAGE
    // -----------------------------
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(27M, ValueProp.Move)
    ];

    // -----------------------------
    // PLAY
    // -----------------------------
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

    // -----------------------------
    // UPGRADE
    // -----------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(6M); // 27 → 33
    }

    // -----------------------------
    // COST (LIVE, STACK-SAFE)
    // -----------------------------
    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        decimal currentCost,
        out decimal modifiedCost)
    {
        modifiedCost = currentCost;

        if (card != this || this.Owner == null)
            return false;

        var discardPile = PileType.Discard.GetPile(this.Owner);
        if (discardPile == null)
            return false;

        int discardCount = discardPile.Cards.Count;

        int reducedCost = BaseCost - discardCount;
        if (reducedCost < 0)
            reducedCost = 0;

        // ✅ Respect ALL other modifiers (potions, relics, etc.)
        modifiedCost = System.Math.Min(currentCost, reducedCost);

        return true;
    }
}