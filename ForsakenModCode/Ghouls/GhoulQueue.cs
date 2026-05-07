using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Ghouls;

public class GhoulQueue
{
    public event Action? OnGhoulsChanged;

    // -------------------------------------------------
    // CAPACITY
    // -------------------------------------------------
    public const int DefaultBaseCapacity = 1;

    private int _baseCapacity = DefaultBaseCapacity;

    public int BaseCapacity => _baseCapacity;
    public int Capacity { get; private set; }

    private readonly List<GhoulModel> _ghouls = new();
    public IReadOnlyList<GhoulModel> Ghouls => _ghouls;

    private readonly Creature _owner;

    public GhoulQueue(Creature owner)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
        RecalculateCapacity();
    }

    // -------------------------------------------------
    // CAPACITY MANAGEMENT
    // -------------------------------------------------
    private void RecalculateCapacity()
    {
        Capacity = Math.Max(0, _baseCapacity);

        TrimExcessGhouls();

        OnGhoulsChanged?.Invoke();
    }

    public void AddBaseCapacity(int amount)
    {
        if (amount <= 0)
            return;

        _baseCapacity += amount;
        RecalculateCapacity();
    }

    public void AddCapacity(int amount)
    {
        if (amount <= 0)
            return;

        Capacity += amount;
        OnGhoulsChanged?.Invoke();
    }

    public void RemoveCapacity(int amount)
    {
        if (amount <= 0)
            return;

        Capacity = Math.Max(0, Capacity - amount);

        TrimExcessGhouls();

        OnGhoulsChanged?.Invoke();
    }

    private void TrimExcessGhouls()
    {
        bool changed = false;

        while (_ghouls.Count > Capacity && _ghouls.Count > 0)
        {
            _ghouls.RemoveAt(0);
            changed = true;
        }

        if (changed)
            OnGhoulsChanged?.Invoke();
    }

    // -------------------------------------------------
    // ENQUEUE
    // -------------------------------------------------
    public async Task Channel(GhoulModel ghoul, PlayerChoiceContext ctx)
    {
        if (ghoul == null)
            throw new ArgumentNullException(nameof(ghoul));

        if (Capacity <= 0)
            return;

        // Evict oldest if full
        if (_ghouls.Count >= Capacity)
        {
            var oldest = _ghouls[0];

            // animation only (safe)
            _ = GhoulUiHelper.AnimateGhoulAttack(oldest.Id);

            // execute effect
            await oldest.OnBeforeTurnEnd(ctx, _owner);

            _ghouls.RemoveAt(0);
        }

        _ghouls.Add(ghoul);

        OnGhoulsChanged?.Invoke();
    }

    // -------------------------------------------------
    // TURN END EXECUTION (SAFE SNAPSHOT)
    // -------------------------------------------------
    public async Task BeforeTurnEnd(PlayerChoiceContext ctx)
    {
        if (_ghouls.Count == 0)
            return;

        // snapshot to avoid mutation issues
        var snapshot = _ghouls.ToList();

        // clear FIRST (important: prevents engine referencing removed units later)
        _ghouls.Clear();

        OnGhoulsChanged?.Invoke();

        foreach (var ghoul in snapshot)
        {
            // fire animation (non-blocking)
            _ = GhoulUiHelper.AnimateGhoulAttack(ghoul.Id);

            // execute effect (this can kill enemies safely now)
            await ghoul.OnBeforeTurnEnd(ctx, _owner);
        }
    }

    // -------------------------------------------------
    // TURN START PASSIVES
    // -------------------------------------------------
    public async Task AfterTurnStart(PlayerChoiceContext ctx)
    {
        if (_ghouls.Count == 0)
            return;

        foreach (var ghoul in _ghouls.ToList())
        {
            await ghoul.OnAfterTurnStart(ctx, _owner);
        }
    }

    // -------------------------------------------------
    // CLEAR
    // -------------------------------------------------
    public void Clear()
    {
        _ghouls.Clear();
        RecalculateCapacity();
    }

    // -------------------------------------------------
    // STACK OPERATIONS
    // -------------------------------------------------
    public void AddStacksToAll(int amount)
    {
        if (amount <= 0 || _ghouls.Count == 0)
            return;

        foreach (var ghoul in _ghouls)
        {
            ghoul.AddStacks(amount);
        }

        OnGhoulsChanged?.Invoke();
    }

    // -------------------------------------------------
    // CONSUME
    // -------------------------------------------------
    public async Task<int> ConsumeLargestGhoul(PlayerChoiceContext ctx)
    {
        if (_ghouls.Count == 0)
            return 0;

        var largest = _ghouls
            .OrderByDescending(g => g.Stacks)
            .First();

        int value = largest.Stacks;

        _ = GhoulUiHelper.AnimateGhoulAttack(largest.Id);

        _ghouls.Remove(largest);

        OnGhoulsChanged?.Invoke();

        return value;
    }

    public async Task<int> ConsumeAllGhouls(PlayerChoiceContext ctx)
    {
        if (_ghouls.Count == 0)
            return 0;

        int total = _ghouls.Sum(g => g.Stacks);

        foreach (var ghoul in _ghouls)
        {
            _ = GhoulUiHelper.AnimateGhoulAttack(ghoul.Id);
        }

        _ghouls.Clear();

        OnGhoulsChanged?.Invoke();

        return total;
    }
}