using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Models.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenGhoulCallCard
    : ForsakenModCard
{
    private int SlotGain => this.IsUpgraded ? 2 : 1;

    public ForsakenGhoulCallCard()
        : base(
            cost: 2,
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

        // ------------------
        // GAIN SLOT(S)
        // ------------------
        var queue =
            GhoulComponent.GetOrCreate(
                creature
            );

        queue.AddCapacity(
            SlotGain
        );

        // ------------------
        // NEXT SKILL COSTS 0
        // ------------------
        await PowerCmd.Apply<
            FreeSkillPower>(
            creature,
            1,
            creature,
            this
        );
        
    }
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            yield return CardKeyword.Exhaust;
        }
    }
    

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        // handled dynamically via SlotGain
    }
}