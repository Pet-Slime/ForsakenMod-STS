using Godot;
using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class GhoulAnimationHelper
{
    internal const string LeavingMeta = "forsaken_ghoul_leaving";

    private static readonly ConditionalWeakTable<Control, Tween> ReturningAttacks = new();

    public static void PlayAttack(Guid ghoulId, Creature owner, Creature target, bool survives)
    {
        var room = NCombatRoom.Instance;
        var node = FindGhoulNode(room, ghoulId, owner);
        if (node == null)
            return;

        var targetNode = room?.GetCreatureNode(target);
        var targetPosition = targetNode == null
            ? node.GlobalPosition
            : targetNode.GlobalPosition + new Vector2(0, -60);

        if (survives && node.GetNodeOrNull<Control>("Visual") is { } visual)
        {
            if (ReturningAttacks.TryGetValue(visual, out var previous) && GodotObject.IsInstanceValid(previous))
                previous.Kill();
            ReturningAttacks.Remove(visual);

            var attack = visual.CreateTween();
            ReturningAttacks.Add(visual, attack);
            attack.TweenProperty(visual, "position", node.ToLocal(targetPosition), 0.22f)
                .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
            attack.TweenProperty(visual, "position", Vector2.Zero, 0.18f);
            attack.TweenCallback(Callable.From(() => { ReturningAttacks.Remove(visual); }));
            return;
        }

        node.SetMeta(LeavingMeta, true);
        var tween = node.CreateTween();
        tween.TweenProperty(node, "global_position", targetPosition, 0.22f)
            .SetTrans(Tween.TransitionType.Back).SetEase(Tween.EaseType.Out);
        tween.TweenProperty(node, "scale", new Vector2(1.6f, 1.6f), 0.12f);
        tween.Parallel().TweenProperty(node, "modulate:a", 0f, 0.12f);
        tween.TweenCallback(Callable.From(node.QueueFree));
    }

    public static void PlayConsume(Guid ghoulId, Creature owner)
    {
        var node = FindGhoulNode(NCombatRoom.Instance, ghoulId, owner);
        if (node == null)
            return;

        node.SetMeta(LeavingMeta, true);
        var tween = node.CreateTween().SetParallel(true);
        tween.TweenProperty(node, "modulate", new Color(0.7f, 0.25f, 1f, 0f), 0.28f);
        tween.TweenProperty(node, "position", node.Position + new Vector2(0, 100), 0.28f);
        tween.TweenProperty(node, "scale", new Vector2(0.85f, 0.85f), 0.25f);
        tween.Chain().TweenCallback(Callable.From(node.QueueFree));
    }

    private static Node2D? FindGhoulNode(NCombatRoom? room, Guid id, Creature owner)
    {
        var creature = room?.GetCreatureNode(owner);
        if (creature == null)
            return null;

        var layer = GhoulUiHelper.FindGhoulLayer(creature);
        if (!GodotObject.IsInstanceValid(layer))
            return null;
        return layer!.GetChildren().OfType<Node2D>().FirstOrDefault(node => !node.IsQueuedForDeletion()
            && !node.HasMeta(LeavingMeta) && node.HasMeta("ghoul_id")
            && node.GetMeta("ghoul_id").AsString() == id.ToString());
    }
}
