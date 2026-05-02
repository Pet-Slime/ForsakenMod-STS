using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Powers;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Factories;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenMeatWagonCard : ForsakenModCard
{
    private const int BaseCorpse = 20;
    private const int UpgradeCorpse = 30;

    public ForsakenMeatWagonCard()
        : base(
            2,
            CardType.Power,
            CardRarity.Rare,
            TargetType.Self)
    {
    }
    

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var owner = this.Owner;
        var combat = this.CombatState;

        if (combat == null)
            return;

        int amount = this.IsUpgraded ? UpgradeCorpse : BaseCorpse;

        // ------------------
        // CREATE CORPSE PILE
        // ------------------
        var corpsePile = this.CombatState.CreateCard<ForsakenCorpsePileCard>(this.Owner);

        corpsePile.SetRaiseAmount(amount);

        var result = await CardPileCmd.AddGeneratedCardToCombat(
            corpsePile,
            PileType.Discard,
            true
        );

// optional but recommended for visual clarity
        CardCmd.PreviewCardPileAdd(result);
        
        
        // ------------------
        // APPLY POWER
        // ------------------
        await PowerCmd.Apply<ForsakenMeatWagonPower>(
            owner.Creature,
            1,
            owner.Creature,
            this
        );
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        // no stat change needed, handled dynamically
    }
}