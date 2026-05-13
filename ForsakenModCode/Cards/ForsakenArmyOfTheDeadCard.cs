using System.Threading.Tasks;
using System.Collections.Generic;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenArmyOfTheDeadCard : ForsakenModCard
{
    public ForsakenArmyOfTheDeadCard()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.None)
    {
    }

    // -------------------------------------------------
    // DYNAMIC VARS
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new RaiseDynamicVar(4);
        }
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

        var queue = GhoulComponent.GetOrCreate(creature);

        // -------------------------------
        // +2 CAPACITY
        // -------------------------------
        queue.AddBaseCapacity(2);

        int raise = (int)this.DynamicVars["Raise"].BaseValue;

        // -------------------------------
        // CHANNEL 2 GHOULS
        // -------------------------------
        await queue.Channel(new GhoulModel(raise), ctx);
        await queue.Channel(new GhoulModel(raise), ctx);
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
        this.DynamicVars["Raise"].UpgradeValueBy(3); 
    }
}