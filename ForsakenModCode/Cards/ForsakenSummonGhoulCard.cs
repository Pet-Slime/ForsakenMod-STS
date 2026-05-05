using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenSummonGhoulCard : ForsakenModCard
{
    private const int RaiseAmount = 8;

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
            yield return new RaiseDynamicVar(RaiseAmount);
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner.Creature;
        var queue = GhoulComponent.GetOrCreate(creature);

        // ------------------
        // CALCULATE OPEN SLOTS
        // ------------------
        int openSlots = queue.Capacity - queue.Ghouls.Count;

        if (openSlots <= 0)
            return;

        // ------------------
        // FILL ALL OPEN SLOTS
        // ------------------
        for (int i = 0; i < openSlots; i++)
        {
            var ghoul = new GhoulModel(RaiseAmount);
            await queue.Channel(ghoul, ctx);
        }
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