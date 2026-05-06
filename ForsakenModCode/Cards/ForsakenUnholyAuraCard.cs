using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenUnholyAuraCard : ForsakenModCard
{
    public ForsakenUnholyAuraCard()
        : base(
            2,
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
            power.SetCreatesUpgradedPlagues(this.IsUpgraded);
        }
    }

    protected override void OnUpgrade()
    {
        // Upgrade enables upgraded plague generation
    }
}