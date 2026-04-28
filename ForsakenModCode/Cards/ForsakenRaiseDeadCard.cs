using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenRaiseDeadCard : RaiseCard
{
    private const int BaseAmount = 5;
    private const int UpgradeAmount = 3;

    public ForsakenRaiseDeadCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.None)
    {
    }

    public override int RaiseAmount =>
        this.IsUpgraded ? BaseAmount + UpgradeAmount : BaseAmount;

    protected override Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        // Raise handled via Hook.AfterCardPlayed
        return Task.CompletedTask;
    }
}