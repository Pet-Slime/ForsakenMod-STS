using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenUnholyAuraCard : ForsakenModCard
{
    public ForsakenUnholyAuraCard()
        : base(
            3,
            CardType.Power,
            CardRarity.Rare,
            TargetType.Self)
    {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Exhaust;
        }
    }

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var power = await PowerCmd.Apply<ForsakenUnholyAuraPower>(
            this.Owner.Creature,
            1,
            this.Owner.Creature,
            this);

        if (power != null)
        {
            power.CreatesUpgradedPlagues = this.IsUpgraded;
        }
    }

    protected override void OnUpgrade()
    {
        // Upgrade effect:
        // Unholy Aura+ causes generated plagues to be upgraded.
        // No stat changes needed.
    }
}