using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace ForsakenMod.ForsakenModCode.Ghouls;

/// <summary>
/// Attaches GhoulQueue to a Creature (player).
/// </summary>
public static class GhoulComponent
{
    private static readonly ConditionalWeakTable<Creature, GhoulQueue> _table = new();

    // -------------------------------------------------
    // GET OR CREATE
    // -------------------------------------------------
    public static GhoulQueue GetOrCreate(Creature creature)
    {
        return _table.GetValue(creature, c => new GhoulQueue(c));
    }

    // -------------------------------------------------
    // GET
    // -------------------------------------------------
    public static GhoulQueue? Get(Creature creature)
    {
        _table.TryGetValue(creature, out var queue);
        return queue;
    }

    // -------------------------------------------------
    // REMOVE
    // -------------------------------------------------
    public static void Remove(Creature creature)
    {
        _table.Remove(creature);
    }
    
    
}