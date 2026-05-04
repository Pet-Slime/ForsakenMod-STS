using Godot;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Entities.Creatures;

public static class GhoulAnimationHelper
{
    public static async Task PlayAttack(
        Creature owner,
        int damage)
    {
        var room = NCombatRoom.Instance;
        if (room == null)
            return;

        var ownerNode = room.GetCreatureNode(owner);
        if (ownerNode == null)
            return;

        var texture = GD.Load<Texture2D>(
            "res://ForsakenMod/images/ghoul.png"
        );

        var sprite = new Sprite2D
        {
            Texture = texture,
            GlobalPosition = ownerNode.GlobalPosition + new Vector2(120, -40),
            Scale = new Vector2(0.6f, 0.6f),
        };

        room.CombatVfxContainer.AddChild(sprite);

        // ----------------------------
        // Find target
        // ----------------------------
        var combat = owner.CombatState;
        if (combat == null)
            return;

        var target = combat
            .GetOpponentsOf(owner)
            .FirstOrDefault(e => e.IsHittable);

        Vector2 end = sprite.GlobalPosition;

        if (target != null)
        {
            var targetNode = room.GetCreatureNode(target);
            if (targetNode != null)
                end = targetNode.GlobalPosition;
        }

        // ----------------------------
        // DASH
        // ----------------------------
        var dash = sprite.CreateTween();

        dash.TweenProperty(sprite, "global_position", end, 0.28f)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.In);

        await sprite.ToSignal(dash, "finished");

        // ----------------------------
        // IMPACT (you can hook damage here later)
        // ----------------------------
        GD.Print("[GHOUL] Impact!");

        // ----------------------------
        // EXPLODE / FADE
        // ----------------------------
        var fade = sprite.CreateTween();

        fade.TweenProperty(sprite, "scale", new Vector2(1.2f, 1.2f), 0.1f);
        fade.TweenProperty(sprite, "modulate:a", 0f, 0.2f);

        await sprite.ToSignal(fade, "finished");

        sprite.QueueFree();
    }
}