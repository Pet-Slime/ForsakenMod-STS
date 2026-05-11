using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Ghouls;

public class GhoulQueue
{
    // -------------------------------------------------
    // EVENTS
    // -------------------------------------------------
    public event Action? OnGhoulsChanged;

    // -------------------------------------------------
    // CONSTANTS
    // -------------------------------------------------
    public const int DefaultBaseCapacity = 1;

    private const int MaxCapacity = 6;

    // -------------------------------------------------
    // STATE
    // -------------------------------------------------
    private int _baseCapacity =
        DefaultBaseCapacity;

    public int BaseCapacity =>
        _baseCapacity;

    public int Capacity
    {
        get;
        private set;
    }

    private readonly List<GhoulModel>
        _ghouls = new();

    public IReadOnlyList<GhoulModel>
        Ghouls => _ghouls;

    private readonly Creature _owner;

    // -------------------------------------------------
    // CONSTRUCTOR
    // -------------------------------------------------
    public GhoulQueue(
        Creature owner)
    {
        _owner =
            owner
            ?? throw new
                ArgumentNullException(
                    nameof(owner)
                );

        RecalculateCapacity();
    }

    // -------------------------------------------------
    // GHOUL DEATH
    // -------------------------------------------------
    private void HandleGhoulDeath(
        GhoulModel ghoul)
    {
        foreach (
            var power
            in _owner.Powers
        )
        {
            if (
                power
                is ForsakenBloodRitePower
                bloodRite
            )
            {
                TaskHelper
                    .RunSafely(
                        bloodRite
                        .OnGhoulDied()
                    );
            }
        }
    }

    // -------------------------------------------------
    // CAPACITY
    // -------------------------------------------------
    private void RecalculateCapacity()
    {
        Capacity =
            Math.Clamp(
                _baseCapacity,
                0,
                MaxCapacity
            );

        TrimExcessGhouls();

        OnGhoulsChanged
            ?.Invoke();
    }

    public void AddBaseCapacity(
        int amount)
    {
        if (amount <= 0)
            return;

        _baseCapacity += amount;

        RecalculateCapacity();
    }

    public void AddCapacity(
        int amount)
    {
        if (amount <= 0)
            return;

        Capacity =
            Math.Clamp(
                Capacity + amount,
                0,
                MaxCapacity
            );

        TrimExcessGhouls();

        OnGhoulsChanged
            ?.Invoke();
    }

    public void RemoveCapacity(
        int amount)
    {
        if (amount <= 0)
            return;

        Capacity =
            Math.Clamp(
                Capacity - amount,
                0,
                MaxCapacity
            );

        TrimExcessGhouls();

        OnGhoulsChanged
            ?.Invoke();
    }

    private void TrimExcessGhouls()
    {
        while (
            _ghouls.Count
            > Capacity
            && _ghouls.Count > 0
        )
        {
            var ghoul =
                _ghouls[0];

            HandleGhoulDeath(
                ghoul
            );

            _ghouls
                .RemoveAt(0);
        }
    }

    // -------------------------------------------------
    // CHANNEL
    // -------------------------------------------------
    public async Task Channel(
        GhoulModel ghoul,
        PlayerChoiceContext ctx)
    {
        if (ghoul == null)
        {
            throw new
                ArgumentNullException(
                    nameof(ghoul)
                );
        }

        if (Capacity <= 0)
            return;

        // -----------------------------
        // EVICT OLDEST
        // -----------------------------
        if (
            _ghouls.Count
            >= Capacity
        )
        {
            var oldest =
                _ghouls[0];

            HandleGhoulDeath(
                oldest
            );

            _ =
                GhoulAnimationHelper
                .PlayAttack(
                    oldest.Id,
                    _owner,
                    oldest.Stacks
                );

            await oldest
                .OnBeforeTurnEnd(
                    ctx,
                    _owner
                );

            _ghouls
                .RemoveAt(0);
        }

        _ghouls.Add(
            ghoul
        );

        OnGhoulsChanged
            ?.Invoke();
    }

    // -------------------------------------------------
    // TURN END
    // -------------------------------------------------
    public async Task
        BeforeTurnEnd(
            PlayerChoiceContext ctx)
    {
        if (
            _ghouls.Count
            == 0
        )
        {
            return;
        }

        var snapshot =
            _ghouls
            .ToList();

        _ghouls.Clear();

        OnGhoulsChanged
            ?.Invoke();

        foreach (
            var ghoul
            in snapshot
        )
        {
            HandleGhoulDeath(
                ghoul
            );

            _ =
                GhoulAnimationHelper
                .PlayAttack(
                    ghoul.Id,
                    _owner,
                    ghoul.Stacks
                );

            await ghoul
                .OnBeforeTurnEnd(
                    ctx,
                    _owner
                );
        }
    }

    // -------------------------------------------------
    // TURN START
    // -------------------------------------------------
    public async Task
        AfterTurnStart(
            PlayerChoiceContext ctx)
    {
        if (
            _ghouls.Count
            == 0
        )
        {
            return;
        }

        foreach (
            var ghoul
            in _ghouls.ToList()
        )
        {
            await ghoul
                .OnAfterTurnStart(
                    ctx,
                    _owner
                );
        }
    }

    // -------------------------------------------------
    // CLEAR
    // -------------------------------------------------
    public void Clear()
    {
        foreach (
            var ghoul
            in _ghouls
        )
        {
            HandleGhoulDeath(
                ghoul
            );
        }

        _ghouls.Clear();

        RecalculateCapacity();
    }

    // -------------------------------------------------
    // COMBAT END
    // -------------------------------------------------
    public void ResetForCombatEnd()
    {
        foreach (
            var ghoul
            in _ghouls.ToList()
        )
        {
            HandleGhoulDeath(
                ghoul
            );
        }

        _ghouls.Clear();

        // reset to 1 slot
        _baseCapacity =
            DefaultBaseCapacity;

        RecalculateCapacity();
    }

    // -------------------------------------------------
    // STACKS
    // -------------------------------------------------
    public void AddStacksToAll(
        int amount)
    {
        if (
            amount <= 0
            || _ghouls.Count
            == 0
        )
        {
            return;
        }

        foreach (
            var ghoul
            in _ghouls
        )
        {
            ghoul
                .AddStacks(
                    amount
                );
        }

        OnGhoulsChanged
            ?.Invoke();
    }

    // -------------------------------------------------
    // CONSUME LARGEST
    // -------------------------------------------------
    public async Task<int>
        ConsumeLargestGhoul(
            PlayerChoiceContext ctx)
    {
        if (
            _ghouls.Count
            == 0
        )
        {
            return 0;
        }

        var largest =
            _ghouls
            .OrderByDescending(
                g => g.Stacks
            )
            .First();

        HandleGhoulDeath(
            largest
        );

        int value =
            largest.Stacks;

        _ =
            GhoulAnimationHelper
                .PlayConsume(
                    largest.Id,
                    _owner
                );

        _ghouls.Remove(
            largest
        );

        OnGhoulsChanged
            ?.Invoke();

        return value;
        
        
    }

    // -------------------------------------------------
    // CONSUME ALL
    // -------------------------------------------------
    public async Task<int>
        ConsumeAllGhouls(
            PlayerChoiceContext ctx)
    {
        if (
            _ghouls.Count
            == 0
        )
        {
            return 0;
        }

        int total =
            _ghouls.Sum(
                g => g.Stacks
            );

        foreach (
            var ghoul
            in _ghouls
        )
        {
            HandleGhoulDeath(
                ghoul
            );

            _ =
                GhoulAnimationHelper
                    .PlayConsume(
                        ghoul.Id,
                        _owner
                    );
        }

        _ghouls.Clear();

        OnGhoulsChanged
            ?.Invoke();

        return total;
    }

    // -------------------------------------------------
    // CONSUME FOR BLOCK
    // -------------------------------------------------
    public async Task<int>
        ConsumeAllForBlock(
            PlayerChoiceContext ctx,
            Creature owner)
    {
        if (
            _ghouls.Count
            == 0
        )
        {
            return 0;
        }

        int totalBlock = 0;

        foreach (
            var ghoul
            in _ghouls.ToList()
        )
        {
            HandleGhoulDeath(
                ghoul
            );

            totalBlock +=
                ghoul.Stacks;

            _ =
                GhoulAnimationHelper
                    .PlayConsume(
                        ghoul.Id,
                        _owner
                    );
        }

        _ghouls.Clear();

        OnGhoulsChanged
            ?.Invoke();

        await CreatureCmd
            .GainBlock(
                owner,
                (decimal)
                totalBlock,
                ValueProp.Move,
                null
            );

        return totalBlock;
    }
}