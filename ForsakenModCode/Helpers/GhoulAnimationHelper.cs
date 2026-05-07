using Godot;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Entities.Creatures;

using ForsakenMod.ForsakenModCode.Helpers;

public static class GhoulAnimationHelper
{
    public static async Task PlayAttack(
        System.Guid ghoulId,
        Creature owner,
        int damage)
    {
        var room = NCombatRoom.Instance;
        if (room == null)
            return;

        // ----------------------------
        // GET GHOUL NODE (REAL NODE)
        // ----------------------------
        var ghoulNode = GetGhoulNode(ghoulId);
        if (ghoulNode == null)
            return;

        var startPos = ghoulNode.GlobalPosition;

        // ----------------------------
        // FIND TARGET
        // ----------------------------
        var combat = owner.CombatState;
        if (combat == null)
            return;

        var target = combat
            .GetOpponentsOf(owner)
            .FirstOrDefault(e => e.IsHittable);

        Vector2 targetPos = startPos;

        if (target != null)
        {
            var targetNode = room.GetCreatureNode(target);
            if (targetNode != null)
                targetPos = targetNode.GlobalPosition;
        }

        // ----------------------------
        // DASH TO TARGET
        // ----------------------------
        var dash = ghoulNode.CreateTween();

        dash.TweenProperty(
                ghoulNode,
                "global_position",
                targetPos,
                0.22f)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.Out);

        await ghoulNode.ToSignal(dash, "finished");

        // ----------------------------
        // IMPACT (damage hook point)
        // ----------------------------
        GD.Print($"[GHOUL] Impact from {ghoulId}");

        // ----------------------------
        // SMALL HIT SCALE (FEEL)
        // ----------------------------
        var hit = ghoulNode.CreateTween();

        hit.TweenProperty(ghoulNode, "scale", new Vector2(1.15f, 1.15f), 0.05f);
        hit.TweenProperty(ghoulNode, "scale", new Vector2(1f, 1f), 0.08f);

        await ghoulNode.ToSignal(hit, "finished");

        // ----------------------------
        // RETURN TO SLOT
        // ----------------------------
        var returnPos = GhoulUiHelper.GetSlotPosition(ghoulId);
        if (returnPos == null)
            return;

        var back = ghoulNode.CreateTween();

        back.TweenProperty(
                ghoulNode,
                "global_position",
                returnPos.Value,
                0.18f)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.In);

        await ghoulNode.ToSignal(back, "finished");
    }

    // -------------------------------------------------
    // FIND GHOUL NODE FROM UI
    // -------------------------------------------------
    private static Node2D? GetGhoulNode(System.Guid ghoulId)
    {
        var root = GetGhoulRoot();
        if (root == null)
            return null;

        return root.GetChildren()
            .OfType<Node2D>()
            .FirstOrDefault(n =>
                n.HasMeta("ghoul_id") &&
                n.GetMeta("ghoul_id").AsString() == ghoulId.ToString());
    }

    private static Node2D? GetGhoulRoot()
    {
        var room = NCombatRoom.Instance;
        if (room == null)
            return null;

        return room.GetChildren()
            .OfType<Node2D>()
            .FirstOrDefault(n => n.Name == "GhoulWorld");
    }
}