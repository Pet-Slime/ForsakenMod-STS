using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenArmyOfTheDeadCard : ForsakenModCard
{
    private const int RaiseAmount = 5;
    private int _repeatCount = 4;

    public ForsakenArmyOfTheDeadCard()
        : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner.Creature;

        for (int i = 0; i < _repeatCount; i++)
        {
            await RaiseHelper.ApplyRaise(ctx, creature, RaiseAmount);

            // small delay for visual clarity
            await Cmd.CustomScaledWait(0.1f, 0.2f);
        }
    }

    protected override void OnUpgrade()
    {
        _repeatCount += 1;
    }
}