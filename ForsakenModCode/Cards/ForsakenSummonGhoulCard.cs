using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;
using Godot;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenSummonGhoulCard : ForsakenModCard
{
    public ForsakenSummonGhoulCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Common,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // DYNAMIC VALUE
    // -------------------------------------------------
    protected override System.Collections.Generic.IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new RaiseDynamicVar(10);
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

        var playerState = creature.Player?.PlayerCombatState;
        if (playerState == null)
            return;

        // ------------------
        // GET RAISE VALUE
        // ------------------
        var raise = this.DynamicVars.Values
            .OfType<RaiseDynamicVar>()
            .First();

        int amount = raise.IntValue;

        // ------------------
        // CREATE GHOUL
        // ------------------
        var ghoul = new GhoulModel(amount);

        // ------------------
        // GET QUEUE
        // ------------------
        var queue = GhoulComponent.GetOrCreate(creature);

        // ------------------
        // CHANNEL
        // ------------------
        await queue.Channel(ghoul, ctx);
        
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        var raise = this.DynamicVars.Values
            .OfType<RaiseDynamicVar>()
            .First();

        raise.UpgradeValueBy(4);
    }

}