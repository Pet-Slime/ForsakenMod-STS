using Godot;
using System;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class GhoulAnimationHelper
{
    // -------------------------------------------------
    // ATTACK
    // -------------------------------------------------
public static async Task
    PlayAttack(
        Guid ghoulId,
        Creature owner,
        int damage)
{
    var room =
        NCombatRoom.Instance;

    if (room == null)
        return;

    // -----------------------------
    // GHOUL NODE
    // -----------------------------
    var ghoulNode =
        GetGhoulNode(
            ghoulId,
            owner
        );

    if (
        ghoulNode == null
        || !GodotObject
            .IsInstanceValid(
                ghoulNode
            )
    )
    {
        return;
    }

    // -----------------------------
    // TARGET
    // -----------------------------
    var combat =
        owner.CombatState;

    if (combat == null)
        return;

    var target =
        combat
            .GetOpponentsOf(
                owner
            )
            .FirstOrDefault(
                e => e.IsHittable
            );

    var startPos =
        ghoulNode
            .GlobalPosition;

    Vector2 targetPos =
        startPos;

    if (target != null)
    {
        var targetNode =
            room.GetCreatureNode(
                target
            );

        if (targetNode != null)
        {
            targetPos =
                targetNode
                    .GlobalPosition
                + new Vector2(
                    0,
                    -60
                );
        }
    }

    // -----------------------------
    // LEAP
    // -----------------------------
    var leapTween =
        ghoulNode
            .CreateTween();

    leapTween
        .TweenProperty(
            ghoulNode,
            "global_position",
            targetPos,
            0.22f
        )
        .SetTrans(
            Tween
                .TransitionType
                .Back
        )
        .SetEase(
            Tween
                .EaseType
                .Out
        );

    if (
        !GodotObject
            .IsInstanceValid(
                ghoulNode
            )
    )
    {
        return;
    }

    await ghoulNode
        .ToSignal(
            leapTween,
            "finished"
        );

    // -----------------------------
    // EXPLOSION
    // -----------------------------
    var explodeTween =
        ghoulNode
            .CreateTween();

    explodeTween
        .SetParallel(
            true
        );

    // flash bright
    explodeTween
        .TweenProperty(
            ghoulNode,
            "modulate",
            Colors.White,
            0.04f
        );

    // expand
    explodeTween
        .TweenProperty(
            ghoulNode,
            "scale",
            new Vector2(
                1.6f,
                1.6f
            ),
            0.12f
        );

    // fade out
    explodeTween
        .TweenProperty(
            ghoulNode,
            "modulate:a",
            0f,
            0.12f
        );

    if (
        !GodotObject
            .IsInstanceValid(
                ghoulNode
            )
    )
    {
        return;
    }

    await ghoulNode
        .ToSignal(
            explodeTween,
            "finished"
        );

    // -----------------------------
    // REMOVE NODE
    // -----------------------------
    if (
        GodotObject
            .IsInstanceValid(
                ghoulNode
            )
    )
    {
        ghoulNode
            .QueueFree();
    }
}

    // -------------------------------------------------
    // CONSUME
    // -------------------------------------------------
    public static async Task PlayConsume(
        Guid ghoulId,
        Creature owner)
    {
        var ghoulNode =
            GetGhoulNode(
                ghoulId,
                owner
            );

        if (
            ghoulNode == null
            || !GodotObject
                .IsInstanceValid(
                    ghoulNode
                )
        )
        {
            return;
        }

        var tween =
            ghoulNode
            .CreateTween();

        tween
            .SetParallel(
                true
            );

        // purple necrotic tint
        tween
            .TweenProperty(
                ghoulNode,
                "modulate",
                new Color(
                    0.7f,
                    0.25f,
                    1f
                ),
                0.12f
            );

        // sink underground
        tween
            .TweenProperty(
                ghoulNode,
                "position",
                ghoulNode
                .Position
                + new Vector2(
                    0,
                    100
                ),
                0.28f
            );

        // fade out
        tween
            .TweenProperty(
                ghoulNode,
                "modulate:a",
                0f,
                0.28f
            );

        // slight shrink
        tween
            .TweenProperty(
                ghoulNode,
                "scale",
                new Vector2(
                    0.85f,
                    0.85f
                ),
                0.25f
            );
        if (!GodotObject.IsInstanceValid(
                ghoulNode))
        {
            return;
        }
        await ghoulNode
            .ToSignal(
                tween,
                "finished"
            );
    }

    // -------------------------------------------------
    // FIND GHOUL NODE
    // -------------------------------------------------
    private static Node2D?
        GetGhoulNode(
            Guid ghoulId,
            Creature owner)
    {
        var ghoulLayer =
            GetGhoulLayer(
                owner
            );

        if (ghoulLayer == null)
            return null;

        return ghoulLayer
            .GetChildren()
            .OfType<Node2D>()
            .FirstOrDefault(
                n =>
                    n.HasMeta(
                        "ghoul_id"
                    )
                    && n
                    .GetMeta(
                        "ghoul_id"
                    )
                    .AsString()
                    == ghoulId
                    .ToString()
            );
    }

    // -------------------------------------------------
    // FIND GHOUL LAYER
    // -------------------------------------------------
    private static Node2D?
        GetGhoulLayer(
            Creature owner)
    {
        var room =
            NCombatRoom.Instance;

        if (room == null)
            return null;

        var playerNode =
            room.GetCreatureNode(
                owner
            );

        if (playerNode == null)
            return null;

        var anchor =
            FindGhoulAnchor(
                playerNode
            );

        if (anchor == null)
            return null;

        return anchor
            .GetNodeOrNull<
                Node2D>(
                "GhoulLayer"
            );
    }

    // -------------------------------------------------
    // FIND GHOUL ANCHOR
    // -------------------------------------------------
    private static Node2D?
        FindGhoulAnchor(
            Node root)
    {
        if (
            root.Name
            .ToString()
            .Contains(
                "GhoulAnchor"
            )
            && root
            is Node2D n
        )
        {
            return n;
        }

        foreach (
            Node child
            in root
            .GetChildren()
        )
        {
            var found =
                FindGhoulAnchor(
                    child
                );

            if (found != null)
            {
                return found;
            }
        }

        return null;
    }
}