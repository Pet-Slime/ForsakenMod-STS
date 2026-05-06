using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenSummonGhoulCard : ForsakenModCard
{
    private const int RaiseAmount = 4;

    public ForsakenSummonGhoulCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override System.Collections.Generic.IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new RaiseDynamicVar(RaiseAmount);
        }
    }

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner.Creature;
        var queue = GhoulComponent.GetOrCreate(creature);

        int baseRaise = this.DynamicVars.Raise().IntValue;
        int raiseAmount = RaiseHelper.GetModifiedRaise(creature, baseRaise);

        int openSlots = queue.Capacity - queue.Ghouls.Count;
        if (openSlots <= 0)
            return;

        for (int i = 0; i < openSlots; i++)
        {
            var ghoul = new GhoulModel(raiseAmount);
            await queue.Channel(ghoul, ctx);
        }
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Raise().UpgradeValueBy(4);
    }
}