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

    public const int DefaultCapacity = 1;

    private readonly List<GhoulModel> _ghouls = new();

    public IReadOnlyList<GhoulModel> Ghouls => _ghouls;

    public int Capacity { get; private set; } = DefaultCapacity;

    private readonly Creature _owner;

    public GhoulQueue(Creature owner)
    {
        _owner = owner ?? throw new ArgumentNullException(nameof(owner));
    }

    // -------------------------------------------------
    // CAPACITY
    // -------------------------------------------------
    public void AddCapacity(int amount)
    {
        Capacity += amount;
        OnGhoulsChanged?.Invoke();
    }

    public void RemoveCapacity(int amount)
    {
        Capacity = Math.Max(0, Capacity - amount);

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

            // 🔥 ANIMATE FIRST (REAL UI GHOUL)
            await GhoulUiHelper.AnimateGhoulAttack(oldest.Id);

            // 🔥 APPLY EFFECT AFTER IMPACT
            await oldest.OnBeforeTurnEnd(ctx, _owner);

            // 🔥 NOW REMOVE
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
        // Copy list so we can safely modify
        var snapshot = _ghouls.ToList();

        foreach (var ghoul in snapshot)
        {
            // 🔥 Animate the REAL ghoul
            await GhoulUiHelper.AnimateGhoulAttack(ghoul.Id);

            // 🔥 Apply damage after impact
            await ghoul.OnBeforeTurnEnd(ctx, _owner);

            // 🔥 Remove from queue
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
    // CLEAR
    // -------------------------------------------------
    public void Clear()
    {
        if (_ghouls.Count == 0)
            return;

        _ghouls.Clear();

        OnGhoulsChanged?.Invoke();
    }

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

    public async Task<int> ConsumeLargestGhoul(PlayerChoiceContext ctx)
    {
        if (_ghouls.Count == 0)
            return 0;

        var largest = _ghouls
            .OrderByDescending(g => g.Stacks)
            .First();

        int value = largest.Stacks;

        // Animate FIRST
        await GhoulUiHelper.AnimateGhoulAttack(largest.Id);

        // Remove AFTER animation
        _ghouls.Remove(largest);

        OnGhoulsChanged?.Invoke();

        return value;
    }

    public async Task<int> ConsumeAllGhouls(PlayerChoiceContext ctx)
    {
        if (_ghouls.Count == 0)
            return 0;

        int total = 0;

        var list = _ghouls.ToList();

        // -------------------------------
        // SUM FIRST
        // -------------------------------
        foreach (var ghoul in list)
        {
            total += ghoul.Stacks;
        }

        // -------------------------------
        // FIRE ALL ANIMATIONS AT ONCE
        // -------------------------------
        var tasks = new List<Task>();

        foreach (var ghoul in list)
        {
            tasks.Add(GhoulUiHelper.AnimateGhoulAttack(ghoul.Id));
        }

        await Task.WhenAll(tasks);

        // -------------------------------
        // CLEAR AFTER
        // -------------------------------
        _ghouls.Clear();
        OnGhoulsChanged?.Invoke();

        return total;
    }
}