using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ForsakenMod.ForsakenModCode.Ghouls;

/// <summary>
/// OrbQueue equivalent for Ghouls.
/// Handles storage, capacity, and lifecycle triggers.
/// </summary>
public class GhoulQueue
{
    public event Action? OnGhoulsChanged;

    // -------------------------------------------------
    // BASE + CURRENT CAPACITY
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

    /// <summary>
    /// Recalculates total capacity from base + modifiers.
    /// </summary>
    private void RecalculateCapacity()
    {
        Capacity = Math.Max(0, _baseCapacity);

        TrimExcessGhouls();

        OnGhoulsChanged?.Invoke();
    }

    /// <summary>
    /// Permanently increases base capacity (relic scaling).
    /// </summary>
    public void AddBaseCapacity(int amount)
    {
        if (amount <= 0)
            return;

        _baseCapacity += amount;
        RecalculateCapacity();
    }

    /// <summary>
    /// Temporary capacity gain (combat effects).
    /// </summary>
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
    // ENQUEUE (CHANNEL)
    // -------------------------------------------------
    public async Task Channel(
        GhoulModel ghoul,
        PlayerChoiceContext ctx)
    {
        if (ghoul == null)
            throw new ArgumentNullException(nameof(ghoul));

        if (Capacity <= 0)
            return;

        // -------------------------------
        // EVICT OLDEST FIRST
        // -------------------------------
        if (_ghouls.Count >= Capacity)
        {
            var oldest = _ghouls[0];

            await GhoulUiHelper.AnimateGhoulAttack(oldest.Id);
            await oldest.OnBeforeTurnEnd(ctx, _owner);

            _ghouls.RemoveAt(0);
        }

        // -------------------------------
        // ADD NEW
        // -------------------------------
        _ghouls.Add(ghoul);

        OnGhoulsChanged?.Invoke();
    }

    // -------------------------------------------------
    // TURN END (ALL GHOULS ATTACK)
    // -------------------------------------------------
    public async Task BeforeTurnEnd(PlayerChoiceContext ctx)
    {
        var snapshot = _ghouls.ToList();

        foreach (var ghoul in snapshot)
        {
            await GhoulUiHelper.AnimateGhoulAttack(ghoul.Id);
            await ghoul.OnBeforeTurnEnd(ctx, _owner);

            _ghouls.Remove(ghoul);
        }

        OnGhoulsChanged?.Invoke();
    }

    // -------------------------------------------------
    // TURN START (Passive)
    // -------------------------------------------------
    public async Task AfterTurnStart(PlayerChoiceContext ctx)
    {
        foreach (var ghoul in _ghouls.ToList())
        {
            await ghoul.OnAfterTurnStart(ctx, _owner);
        }
    }

    // -------------------------------------------------
    // CLEAR (USED ON COMBAT START)
    // -------------------------------------------------
    public void Clear()
    {
        _ghouls.Clear();

        // 🔥 IMPORTANT: reset capacity to base every combat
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

        await GhoulUiHelper.AnimateGhoulAttack(largest.Id);

        _ghouls.Remove(largest);

        OnGhoulsChanged?.Invoke();

        return value;
    }

    public async Task<int> ConsumeAllGhouls(PlayerChoiceContext ctx)
    {
        if (_ghouls.Count == 0)
            return 0;

        int total = _ghouls.Sum(g => g.Stacks);

        var tasks = new List<Task>();

        foreach (var ghoul in _ghouls)
        {
            tasks.Add(GhoulUiHelper.AnimateGhoulAttack(ghoul.Id));
        }

        await Task.WhenAll(tasks);

        _ghouls.Clear();

        OnGhoulsChanged?.Invoke();

        return total;
    }
}