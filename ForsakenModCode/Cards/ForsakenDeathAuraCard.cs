using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenDeathAuraCard : ForsakenModCard
{
    private const int BaseBoost = 5;

    public ForsakenDeathAuraCard()
        : base(
            cost: 2,
            type: CardType.Power,
            rarity: CardRarity.Rare,
            target: TargetType.Self)
    {
    }

    // ----------------------------------
    // DISPLAY
    // ----------------------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DynamicVar("Raise", BaseBoost);
        }
    }

    // ----------------------------------
    // PLAY
    // ----------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        await PowerCmd.Apply<RaiseBoostPower>(
            this.Owner.Creature,
            BaseBoost,
            this.Owner.Creature,
            this
        );
    }

    // ----------------------------------
    // UPGRADE
    // ----------------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars["Raise"].UpgradeValueBy(2); // 5 → 7 feels good
    }
}