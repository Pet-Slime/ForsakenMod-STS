using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenBloodAuraCard : ForsakenModCard
{
    private const int BlockAmount = 3;
    private const int UpgradeBlockAmount = 5;

    public ForsakenBloodAuraCard()
        : base(
            3,
            CardType.Power,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    private int CurrentBlock =>
        this.IsUpgraded
            ? UpgradeBlockAmount
            : BlockAmount;

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        await PowerCmd.Apply<ForsakenBloodAuraPower>(
            this.Owner.Creature,
            CurrentBlock,
            this.Owner.Creature,
            this);
    }
}