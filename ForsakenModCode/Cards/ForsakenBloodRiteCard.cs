using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenBloodRiteCard
    : ForsakenModCard
{
    private const int BaseHeal = 1;
    private const int UpgradeHeal = 1;

    public ForsakenBloodRiteCard()
        : base(
            cost: 1,
            type: CardType.Power,
            rarity: CardRarity.Uncommon,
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

        await PowerCmd.Apply<
            ForsakenBloodRitePower>(
            creature,
            BaseHeal + (
                this.IsUpgraded
                    ? UpgradeHeal
                    : 0
            ),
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