using ForsakenMod.ForsakenModCode.Cards;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Ghouls;

public class GhoulQueue(Creature owner)
{
    public const int DefaultBaseCapacity = 1;
    public const int MaxCapacity = 6;

    private readonly ICombatState? _combat = owner.CombatState;
    private readonly List<GhoulModel> _ghouls = new();
    private int _baseCapacity = DefaultBaseCapacity;
    private int _bonusCapacity;

    public event Action? OnGhoulsChanged;
    public int BaseCapacity => _baseCapacity;
    public int Capacity => Math.Clamp(_baseCapacity + _bonusCapacity
        + (owner.GetPower<ForsakenTemporaryGhoulSlotsPower>()?.Amount ?? 0), 0, MaxCapacity);
    public IReadOnlyList<GhoulModel> Ghouls => _ghouls;
    public int TotalRaise => _ghouls.Sum(ghoul => ghoul.Stacks);

    internal bool BelongsTo(ICombatState? combat) => combat == _combat;

    private bool CanContinueCombat() => _combat != null && owner.CombatState == _combat
        && owner.IsAlive && !CombatManager.Instance.IsOverOrEnding;

    private async Task HandleGhoulDeath(PlayerChoiceContext context, GhoulModel ghoul)
    {
        if (owner.Player is not { } player || owner.CombatState != _combat || owner.IsDead)
            return;

        if (owner.GetPower<ForsakenAllWillServePower>() is { } allWillServe)
            await allWillServe.OnGhoulDeath(context);

        foreach (var corpsePile in player.Deck.Cards.OfType<ForsakenCorpsePileCard>())
            corpsePile.OnGhoulDeath();
        if (player.PlayerCombatState is { } playerCombat)
        {
            foreach (var corpsePile in playerCombat.AllCards.OfType<ForsakenCorpsePileCard>().ToArray())
                corpsePile.OnGhoulDeath();
        }

        if (CanContinueCombat() && owner.GetPower<ForsakenCorpseExplodePower>() is { } corpseExplode)
            await corpseExplode.OnGhoulDeath(context);

        if (ghoul.IsPlagued && CanContinueCombat())
        {
            var result = await PlaguedHelper.AddRandomPlague(player, PileType.Discard);
            CardCmd.PreviewCardPileAdd(result);
        }
    }

    public void AddBaseCapacity(int amount)
    {
        if (amount <= 0)
            return;

        _baseCapacity += amount;
        NotifyChanged();
    }

    public void AddCapacity(int amount)
    {
        if (amount <= 0)
            return;

        _bonusCapacity += amount;
        NotifyChanged();
    }

    internal async Task OnCapacityChanged(PlayerChoiceContext context)
    {
        while (_ghouls.Count > Capacity && CanContinueCombat())
        {
            var ghoul = _ghouls[0];
            _ghouls.RemoveAt(0);
            GhoulAnimationHelper.PlayConsume(ghoul.Id, owner);
            await HandleGhoulDeath(context, ghoul);
        }
        NotifyChanged();
    }

    internal void TransformGhouls()
    {
        foreach (var ghoul in _ghouls)
            ghoul.IsAbomination = true;
        NotifyChanged();
    }

    public async Task Channel(GhoulModel ghoul, PlayerChoiceContext context)
    {
        if (!CanContinueCombat() || Capacity <= 0)
            return;

        ghoul.IsAbomination = owner.HasPower<ForsakenFleshworkPower>();
        if (_ghouls.Count == Capacity && _ghouls[0].IsAbomination)
        {
            var oldest = _ghouls[0];
            await oldest.OnBeforeTurnEnd(context, owner);
            if (!CanContinueCombat())
                return;

            if (_ghouls.Contains(oldest))
            {
                oldest.AddStacks(ghoul.Stacks);
                NotifyChanged();
                return;
            }
        }

        while (_ghouls.Count >= Capacity && Capacity > 0 && CanContinueCombat())
        {
            var oldest = _ghouls[0];
            _ghouls.RemoveAt(0);
            await oldest.OnBeforeTurnEnd(context, owner);
            await HandleGhoulDeath(context, oldest);
        }

        if (CanContinueCombat() && Capacity > 0)
            _ghouls.Add(ghoul);

        NotifyChanged();
    }

    public async Task BeforeTurnEnd(PlayerChoiceContext context)
    {
        foreach (var ghoul in _ghouls.ToArray())
        {
            if (!CanContinueCombat())
                break;

            if (!TakeForAttack(ghoul))
                continue;

            await ghoul.OnBeforeTurnEnd(context, owner);
            if (!ghoul.IsAbomination)
                await HandleGhoulDeath(context, ghoul);
        }
        NotifyChanged();
    }

    public void ClearGhouls()
    {
        _ghouls.Clear();
        NotifyChanged();
    }

    public void ResetForCombatEnd()
    {
        _baseCapacity = DefaultBaseCapacity;
        _bonusCapacity = 0;
        ClearGhouls();
    }

    public void AddStacksToAll(int amount)
    {
        if (amount <= 0 || _ghouls.Count == 0)
            return;

        foreach (var ghoul in _ghouls)
            ghoul.AddStacks(amount);
        NotifyChanged();
    }

    public void SetModeForAll(GhoulMode mode)
    {
        foreach (var ghoul in _ghouls)
            ghoul.SetMode(mode);
        NotifyChanged();
    }

    public async Task<int> ConsumeLargestGhoul(PlayerChoiceContext context) =>
        (await ConsumeOne(context, _ghouls.OrderByDescending(ghoul => ghoul.Stacks).FirstOrDefault()))?.Stacks ?? 0;

    public async Task<int> ConsumeSmallestGhoul(PlayerChoiceContext context) =>
        (await ConsumeOne(context, _ghouls.OrderBy(ghoul => ghoul.Stacks).FirstOrDefault()))?.Stacks ?? 0;

    internal async Task<int> ConsumeSmallestGhouls(PlayerChoiceContext context, int count)
    {
        int consumed = 0;
        foreach (var ghoul in _ghouls.OrderBy(ghoul => ghoul.Stacks).Take(count).ToArray())
        {
            if (await ConsumeOne(context, ghoul) != null)
                consumed++;
        }

        return consumed;
    }

    private async Task<GhoulModel?> ConsumeOne(PlayerChoiceContext context, GhoulModel? ghoul)
    {
        if (ghoul == null || !CanContinueCombat() || !_ghouls.Remove(ghoul))
            return null;

        GhoulAnimationHelper.PlayConsume(ghoul.Id, owner);
        await HandleGhoulDeath(context, ghoul);
        NotifyChanged();
        return ghoul;
    }

    public async Task<int> ConsumeAllGhouls(PlayerChoiceContext context)
    {
        if (!CanContinueCombat())
            return 0;

        var snapshot = _ghouls.ToArray();
        _ghouls.Clear();
        foreach (var ghoul in snapshot)
        {
            GhoulAnimationHelper.PlayConsume(ghoul.Id, owner);
            await HandleGhoulDeath(context, ghoul);
        }
        NotifyChanged();
        return snapshot.Sum(ghoul => ghoul.Stacks);
    }

    public async Task<int> ConsumeAllForBlock(PlayerChoiceContext context, Creature receiver)
    {
        int block = await ConsumeAllGhouls(context);
        if (block > 0 && CanContinueCombat())
            await CreatureCmd.GainBlock(receiver, block, ValueProp.Move, null);
        return block;
    }

    public async Task CommandAttackTarget(PlayerChoiceContext context, Creature target)
    {
        foreach (var ghoul in _ghouls.ToArray())
        {
            if (!CanContinueCombat() || !target.IsAlive)
                break;

            if (!TakeForAttack(ghoul))
                continue;

            await ghoul.AttackTarget(context, target, owner);
            if (!ghoul.IsAbomination)
                await HandleGhoulDeath(context, ghoul);
        }
        NotifyChanged();
    }

    private bool TakeForAttack(GhoulModel ghoul) =>
        ghoul.IsAbomination ? _ghouls.Contains(ghoul) : _ghouls.Remove(ghoul);

    private void NotifyChanged() => OnGhoulsChanged?.Invoke();
}
