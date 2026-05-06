using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Helpers;
using Godot;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenUnholyAuraPower : ForsakenModPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    private bool _createsUpgradedPlagues;

    public void SetCreatesUpgradedPlagues(bool value)
    {
        _createsUpgradedPlagues = value;
    }

    public bool ShouldUpgradeGeneratedPlagues()
    {
        return _createsUpgradedPlagues;
    }

    // ------------------
    // CORE LOGIC (THIS IS THE FIX)
    // ------------------
    public override async Task AfterCardPlayed(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var card = play?.Card;
        if (card == null)
            return;

        // Only trigger on STRIKE
        if (card.Tags == null || !card.Tags.Contains(CardTag.Strike))
            return;

        GD.Print("[Aura] Strike detected → triggering plagued");

        await PlaguedHelper.TriggerIfPlagued(ctx, card);
    }
}