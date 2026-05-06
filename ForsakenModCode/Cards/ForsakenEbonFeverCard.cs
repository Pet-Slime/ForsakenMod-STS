using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenEbonFeverCard : ForsakenModCard
{
    public ForsakenEbonFeverCard()
        : base(
            cost: 1,
            type: CardType.Skill,
            rarity: CardRarity.Uncommon,
            target: TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new CardsVar(3);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        await CardPileCmd.Draw(
            ctx,
            this.DynamicVars.Cards.BaseValue,
            this.Owner);
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Cards.UpgradeValueBy(1);
    }

    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        decimal currentCost,
        out decimal modifiedCost)
    {
        modifiedCost = currentCost;

        if (card != this)
            return false;

        var discard = PileType.Discard.GetPile(this.Owner);

        int plagueCount = discard.Cards.Count(c => c is PlagueCard);

        modifiedCost = 1 + plagueCount;
        return true;
    }
}