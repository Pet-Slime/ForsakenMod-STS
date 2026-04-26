using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using System.Threading.Tasks;

using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenGraveStrengthCard : ForsakenModCard
{
    // Empower amount:
    // Base = discard up to 2 cards
    // Upgrade = discard up to 3 cards
    private int _empowerCount = 2;

    public ForsakenGraveStrengthCard()
        : base(
            2,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.None)
    {
        // Card exhausts after use
        this.AddKeyword(CardKeyword.Exhaust);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        // Discard up to X cards and total their costs
        int totalCost = await DiscardValueHelper.DiscardAndSum(
            ctx,
            this.Owner,
            _empowerCount,
            this);

        // Half rounded up
        int strength = (totalCost + 1) / 2;

        if (strength <= 0)
            return;

        await PowerCmd.Apply(
            ModelDb.Power<StrengthPower>().ToMutable(),
            this.Owner.Creature,
            strength,
            this.Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        // Empower 2 -> Empower 3
        _empowerCount = 3;
    }
}
