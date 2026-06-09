using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Cards;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Ghouls;

public class GhoulQueue
{
    // -------------------------------------------------
    // EVENTS
    // -------------------------------------------------
    public event Action?
        OnGhoulsChanged;

    // -------------------------------------------------
    // CONSTANTS
    // -------------------------------------------------
    public const int
        DefaultBaseCapacity =
            1;
    
    private int _temporaryCapacity;
    
    public const int
        MaxCapacity =
            6;

    // -------------------------------------------------
    // STATE
    // -------------------------------------------------
    private int
        _baseCapacity =
            DefaultBaseCapacity;

    public int
        BaseCapacity
        =>
            _baseCapacity;
    private int
        _bonusCapacity =
            0;

    public int
        Capacity
    {
        get;
        private set;
    }

    private readonly
        List<GhoulModel>
        _ghouls =
            new();

    public IReadOnlyList<
        GhoulModel>
        Ghouls
        =>
            _ghouls;
// -------------------------------------------------
// TOTAL ACTIVE RAISE
// -------------------------------------------------
    public int
        TotalRaise
        =>
            _ghouls
                .Sum(
                    g =>
                        g.Stacks
                );
    
    private readonly
        Creature
        _owner;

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
    // COMBAT SAFETY
    // -------------------------------------------------
    private bool
        CanContinueCombat()
    {
        var combat =
            _owner
                ?.CombatState;

        if (
            combat == null
        )
        {
            return false;
        }
        

        return combat
            .GetOpponentsOf(
                _owner
            )
            .Any(
                e =>
                    e
                        .IsAlive
            );
    }

// -------------------------------------------------
// GHOUL DEATH
// -------------------------------------------------
    private async Task
        HandleGhoulDeath(
            GhoulModel ghoul)
    {
        var player =
            _owner
                .Player;

        if (
            player == null
        )
        {
            return;
        }
// -----------------------------
// ALL WILL SERVE
// -----------------------------
        var allWillServe =
            _owner
                .GetPower<
                    ForsakenAllWillServePower>();

        if (
            allWillServe
            != null
        )
        {
            await allWillServe
                .OnGhoulDeath(
                    new ThrowingPlayerChoiceContext()
                );
        }
        
// -----------------------------
// CORPSE PILE
// -----------------------------
        foreach (
            var card
            in player
                .Deck
                .Cards
        )
        {
            if (
                card
                is ForsakenCorpsePileCard
                corpsePile
            )
            {
                corpsePile
                    .OnGhoulDeath();
            }
        }
        // -----------------------------
// CORPSE EXPLODE
// -----------------------------
        var corpseExplode =
            _owner
                .GetPower<
                    ForsakenCorpseExplodePower>();

        if (
            corpseExplode
            != null
        )
        {
            await corpseExplode
                .OnGhoulDeath(
                    new ThrowingPlayerChoiceContext()
                );
        }
        // -----------------------------
        // PLAGUED GHOUL
        // -----------------------------
        if (
            ghoul.IsPlagued
        )
        {
            var source =
                PileType
                    .Draw
                    .GetPile(
                        player
                    )
                    .Cards
                    .FirstOrDefault()

                ??

                PileType
                    .Discard
                    .GetPile(
                        player
                    )
                    .Cards
                    .FirstOrDefault();

            if (
                source != null
            )
            {
                var result =
                    await PlaguedHelper
                        .CreateRandomPlagueWithPreview(
                            source,
                            PileType
                                .Discard
                        );

                if (
                    result != null
                )
                {
                    var previewResult =
                        result.Value;

                    CardCmd
                        .PreviewCardPileAdd(
                            previewResult
                        );

                    await Cmd
                        .Wait(
                            0.15f
                        );

                    await Cmd
                        .CustomScaledWait(
                            0.80f,
                            1.00f
                        );
                }
            }
        }
    }
    // -------------------------------------------------
    // CAPACITY
    // -------------------------------------------------
    private void
        RecalculateCapacity()
    {
        Capacity =
            Math.Clamp(
                _baseCapacity
                +
                _bonusCapacity
                +
                _temporaryCapacity,
                0,
                MaxCapacity
            );

        TrimExcessGhouls();

        OnGhoulsChanged
            ?.Invoke();
    }

    public void
        AddBaseCapacity(
            int amount)
    {
        if (
            amount <= 0
        )
        {
            return;
        }

        _baseCapacity +=
            amount;

        RecalculateCapacity();
    }

    public void
        AddCapacity(
            int amount)
    {
        if (
            amount <= 0
        )
        {
            return;
        }

        _bonusCapacity +=
            amount;

        RecalculateCapacity();
    }

    public void
        RemoveCapacity(
            int amount)
    {
        if (
            amount <= 0
        )
        {
            return;
        }

        _bonusCapacity -=
            amount;

        RecalculateCapacity();
    }
    // -------------------------------------------------
// TEMP CAPACITY
// -------------------------------------------------
    public void
        AddTemporaryCapacity(
            int amount)
    {
        if (
            amount <= 0
        )
        {
            return;
        }

        _temporaryCapacity +=
            amount;

        RecalculateCapacity();
    }

    public void
        RemoveTemporaryCapacity(
            int amount)
    {
        if (
            amount <= 0
        )
        {
            return;
        }

        _temporaryCapacity -=
            amount;

        if (
            _temporaryCapacity
            < 0
        )
        {
            _temporaryCapacity =
                0;
        }

        RecalculateCapacity();
    }

    private void
        TrimExcessGhouls()
    {
        while (
            _ghouls.Count
            > Capacity
        )
        {
            var ghoul =
                _ghouls[0];

            _ =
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
    public async Task
        Channel(
            GhoulModel ghoul,
            PlayerChoiceContext ctx)
    {
        ArgumentNullException
            .ThrowIfNull(
                ghoul
            );

        if (
            Capacity <= 0
        )
        {
            return;
        }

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

            _ghouls
                .RemoveAt(0);

            await HandleGhoulDeath(
                oldest
            );

            if (
                CanContinueCombat()
            )
            {
                await GhoulAnimationHelper
                    .PlayAttack(
                        oldest.Id,
                        _owner,
                        oldest.Stacks
                    );

                if (
                    CanContinueCombat()
                )
                {
                    await oldest
                        .OnBeforeTurnEnd(
                            ctx,
                            _owner
                        );
                }
            }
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

        foreach (
            var ghoul
            in snapshot
        )
        {
            if (
                !CanContinueCombat()
            )
            {
                break;
            }

            // Remove early so
            // stale state can't linger
            _ghouls.Remove(
                ghoul
            );

            await GhoulAnimationHelper
                .PlayAttack(
                    ghoul.Id,
                    _owner,
                    ghoul.Stacks
                );

            if (
                !CanContinueCombat()
            )
            {
                break;
            }

            await ghoul
                .OnBeforeTurnEnd(
                    ctx,
                    _owner
                );

// -----------------------------
// COMBAT ENDED
// STOP IMMEDIATELY
// -----------------------------
            if (
                _owner
                    .CombatState
                == null
            )
            {
                return;
            }

            await HandleGhoulDeath(
                ghoul
            );

// -----------------------------
// COMBAT ENDED
// AFTER DEATH EFFECT
// -----------------------------
            if (
                _owner
                    .CombatState
                == null
            )
            {
                return;
            }

            if (
                !CanContinueCombat()
            )
            {
                break;
            }

            await GhoulAnimationHelper
                .PlayConsume(
                    ghoul.Id,
                    _owner
                );
        }

        _ghouls.Clear();

        OnGhoulsChanged
            ?.Invoke();
    }

    // -------------------------------------------------
    // CLEAR
    // -------------------------------------------------
    public void
        Clear()
    {
        foreach (
            var ghoul
            in _ghouls
        )
        {
            _ =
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
    public void
        ResetForCombatEnd()
    {
        _ghouls.Clear();

        _baseCapacity =
            DefaultBaseCapacity;
        _bonusCapacity =
            0;
        _temporaryCapacity =
            0;

        RecalculateCapacity();
    }

    // -------------------------------------------------
    // STACKS
    // -------------------------------------------------
    public void
        AddStacksToAll(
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
// SET MODE FOR ALL
// -------------------------------------------------
    public void
        SetModeForAll(
            GhoulMode mode)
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
            in _ghouls
        )
        {
            ghoul
                .SetMode(
                    mode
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
                    g =>
                        g.Stacks
                )
                .First();

        _ghouls.Remove(
            largest
        );

        await HandleGhoulDeath(
            largest
        );

        await GhoulAnimationHelper
            .PlayConsume(
                largest.Id,
                _owner
            );

        OnGhoulsChanged
            ?.Invoke();

        return
            largest
                .Stacks;
    }

    
    // -------------------------------------------------
// CONSUME SMALLEST
// -------------------------------------------------
    public async Task<int>
        ConsumeSmallestGhoul(
            PlayerChoiceContext ctx)
    {
        if (
            _ghouls.Count
            == 0
        )
        {
            return 0;
        }

        var smallest =
            _ghouls
                .OrderBy(
                    g =>
                        g.Stacks
                )
                .First();

        _ghouls.Remove(
            smallest
        );

        await HandleGhoulDeath(
            smallest
        );

        await GhoulAnimationHelper
            .PlayConsume(
                smallest.Id,
                _owner
            );

        OnGhoulsChanged
            ?.Invoke();

        return
            smallest
                .Stacks;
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

        var snapshot =
            _ghouls
                .ToList();

        int total =
            snapshot
                .Sum(
                    g =>
                        g.Stacks
                );

        _ghouls.Clear();

        foreach (
            var ghoul
            in snapshot
        )
        {
            await HandleGhoulDeath(
                ghoul
            );

            await GhoulAnimationHelper
                .PlayConsume(
                    ghoul.Id,
                    _owner
                );
        }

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

        // -----------------------------
        // SNAPSHOT
        // -----------------------------
        var snapshot =
            _ghouls
                .ToList();

        _ghouls.Clear();

        int totalBlock =
            snapshot
                .Sum(
                    g =>
                        g.Stacks
                );

        // -----------------------------
        // CONSUME FX
        // -----------------------------
        foreach (
            var ghoul
            in snapshot
        )
        {
            await HandleGhoulDeath(
                ghoul
            );

            await GhoulAnimationHelper
                .PlayConsume(
                    ghoul.Id,
                    _owner
                );
        }

        OnGhoulsChanged
            ?.Invoke();

        // -----------------------------
        // GAIN BLOCK
        // -----------------------------
        await CreatureCmd
            .GainBlock(
                owner,
                (decimal)
                totalBlock,
                ValueProp
                    .Move,
                null
            );

        return
            totalBlock;
    }
    
    // -------------------------------------------------
// COMMAND ATTACK TARGET
// Used by Dark Command
// -------------------------------------------------
    public async Task
        CommandAttackTarget(
            PlayerChoiceContext ctx,
            Creature target)
    {
        if (
            target is not
            {
                IsAlive: true
            }
        )
        {
            return;
        }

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

        foreach (
            var ghoul
            in snapshot
        )
        {
            if (
                !target
                    .IsAlive
            )
            {
                break;
            }

            _ghouls.Remove(
                ghoul
            );

            await GhoulAnimationHelper
                .PlayAttack(
                    ghoul.Id,
                    _owner,
                    ghoul.Stacks
                );

            await ghoul
                .AttackTarget(
                    ctx,
                    target,
                    _owner
                );

            await HandleGhoulDeath(
                ghoul
            );

            await GhoulAnimationHelper
                .PlayConsume(
                    ghoul.Id,
                    _owner
                );

            await Cmd
                .CustomScaledWait(
                    0.08f,
                    0.12f
                );
        }

        OnGhoulsChanged
            ?.Invoke();
    }
}