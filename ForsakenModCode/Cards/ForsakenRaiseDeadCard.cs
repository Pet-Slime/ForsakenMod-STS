using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenRaiseDeadCard : RaiseCard
{
    private const int BaseAmount = 12;
    private const int UpgradeAmount = 4;

    public ForsakenRaiseDeadCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.None)
    {
    }

    // ------------------
    // BASE VALUE (used by DynamicVar)
    // ------------------
    protected override int BaseRaise => BaseAmount;

    // ------------------
    // PLAY
    // ------------------
    protected override Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        // Raise handled by global hook
        return Task.CompletedTask;
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars["Raise"].UpgradeValueBy(UpgradeAmount);
    }
}