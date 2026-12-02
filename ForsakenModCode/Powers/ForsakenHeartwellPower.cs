using System.Runtime.CompilerServices;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenHeartwellPower : ForsakenModPower
{
    // Only Heartwells active at the start of this play can contribute to its heal.
    private static readonly ConditionalWeakTable<CardPlay, PendingHeal> PendingHeals = new();
    private sealed record PendingHeal(int Amount);

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => $"{MainFile.ResPath}/images/powers/power.png";
    public override string CustomBigIconPath => $"{MainFile.ResPath}/images/powers/big/power.png";

    public override Task BeforeCardPlayed(CardPlay play)
    {
        if (play.Player == Owner.Player && Amount > 0 && play.Card.Tags.Contains(ForsakenTags.Blood))
            PendingHeals.Add(play, new PendingHeal(Amount));

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Player != Owner.Player || !PendingHeals.TryGetValue(play, out var heal))
            return;

        PendingHeals.Remove(play);
        if (Owner.IsDead || CombatManager.Instance.IsOverOrEnding)
            return;

        Flash();
        await CreatureCmd.Heal(Owner, heal.Amount);
    }
}
