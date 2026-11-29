using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Helpers;

internal static class PlagueDrawChain
{
    internal const int NormalPlagueCount = 20;

    private static readonly AsyncLocal<ReplacementDraw?> PendingReplacement = new();
    private static readonly AsyncLocal<FastPlay?> AcceleratedPlay = new();
    private static readonly AsyncLocal<DrawTrace?> TrackedDraw = new();

    private sealed record ReplacementDraw(PlayerChoiceContext Context, Player Player, int HistoryStart, int Count)
    {
        internal bool Claimed { get; set; }
        internal bool Active { get; set; } = true;
    }

    private sealed record FastPlay(CardModel Card)
    {
        internal bool Active { get; set; } = true;
    }

    private sealed record DrawTrace(PlayerChoiceContext Context, Player Owner)
    {
        internal bool Active { get; set; } = true;
        internal Dictionary<CardModel, CardModel?> FinalReplacements { get; } = new();

        internal CardModel? Resolve(CardModel card) =>
            FinalReplacements.TryGetValue(card, out var replacement) ? replacement : card;
    }

    internal static async Task<CardModel[]> DrawFollowingReplacements(PlayerChoiceContext context, Player player, int count)
    {
        var previous = TrackedDraw.Value;
        var trace = new DrawTrace(context, player);
        TrackedDraw.Value = trace;
        try
        {
            // Follow only the roots returned by this draw command. Other draws caused by
            // auto-plays, healing or pile changes may share the owner and choice context.
            var drawn = await CardPileCmd.Draw(context, count, player);
            return drawn.Select(trace.Resolve).OfType<CardModel>().Distinct().ToArray();
        }
        finally
        {
            trace.Active = false;
            TrackedDraw.Value = previous;
        }
    }

    internal static bool IsAccelerating(CardModel card) =>
        AcceleratedPlay.Value is { Active: true } play && play.Card == card;

    internal static int ClaimReplacement(PlayerChoiceContext context, Player player, CardDrawnEntry entry)
    {
        var pending = PendingReplacement.Value;
        if (pending is not { Claimed: false, Active: true } || pending.Player != player || pending.Context != context)
            return 0;

        // Other draw hooks can draw a card before this hook sees the original replacement.
        var first = CombatManager.Instance.History.Entries.Skip(pending.HistoryStart)
            .OfType<CardDrawnEntry>().FirstOrDefault(draw => draw.Actor == player.Creature);
        if (!ReferenceEquals(first, entry))
            return 0;

        pending.Claimed = true;
        return pending.Count;
    }

    internal static async Task DrawReplacement(PlayerChoiceContext context, Player player, int count, Func<Task> draw)
    {
        var previous = PendingReplacement.Value;
        var pending = new ReplacementDraw(context, player, CombatManager.Instance.History.Entries.Count(), count);
        PendingReplacement.Value = pending;
        try
        {
            await draw();
        }
        finally
        {
            pending.Active = false;
            PendingReplacement.Value = previous;
        }
    }

    internal static async Task DrawReplacement(PlayerChoiceContext context, CardModel original, int count)
    {
        var trace = TrackedDraw.Value;
        CardModel? replacement = null;
        await DrawReplacement(context, original.Owner, count, async () =>
        {
            replacement = await CardPileCmd.Draw(context, original.Owner);
        });

        // The replacement's own follow-up draws have resolved by the time Draw returns.
        if (trace is { Active: true } && trace.Context == context && trace.Owner == original.Owner)
            trace.FinalReplacements[original] = replacement == null ? null : trace.Resolve(replacement);
    }

    internal static async Task AutoPlay(PlayerChoiceContext context, CardModel card, bool accelerate)
    {
        var previous = AcceleratedPlay.Value;
        var play = accelerate ? new FastPlay(card) : null;
        AcceleratedPlay.Value = play;
        try
        {
            await CardCmd.AutoPlay(context, card, null);
        }
        finally
        {
            if (play != null)
                play.Active = false;
            AcceleratedPlay.Value = previous;
        }
    }

    internal static bool ShouldAccelerate(CardPileAddResult result)
    {
        if (!result.success)
            return false;

        var card = result.cardAdded;
        if (IsAccelerating(card))
            return true;

        return PendingReplacement.Value is { Claimed: false, Active: true, Count: >= NormalPlagueCount } pending
            && card.Owner == pending.Player
            && result.oldPile?.Type == PileType.Draw
            && card.Pile?.Type == PileType.Hand
            && card.Tags.Contains(ForsakenTags.Plague)
            && card.Keywords.Contains(ForsakenKeywords.Virulent);
    }
}
