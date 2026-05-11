using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenBloodWellCard
    : ForsakenModCard
{
    private const int BaseBonus = 1;
    private const int UpgradeBonus = 1;

    public ForsakenBloodWellCard()
        : base(
            cost: 1,
            type: CardType.Power,
            rarity: CardRarity.Rare,
            target: TargetType.Self)
    {
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner?.Creature;
        if (creature == null)
            return;

        int amount =
            BaseBonus +
            (this.IsUpgraded
                ? UpgradeBonus
                : 0);

        await PowerCmd.Apply<
            ForsakenBloodWellPower>(
            creature,
            amount,
            creature,
            this
        );
    }
    
    // -------------------------------------------------
    // TAGS
    // -------------------------------------------------
    protected override HashSet<CardTag> CanonicalTags =>
        new()
        {
            ForsakenTags.Blood
        };
}