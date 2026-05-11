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
    public static async Task PlayAttack(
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

        var startPos =
            ghoulNode
            .GlobalPosition;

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
        // LEAP ARC
        // -----------------------------
        var leapTarget =
            targetPos
            + new Vector2(
                0,
                -40
            );

        var dash =
            ghoulNode
            .CreateTween();

        dash
            .TweenProperty(
                ghoulNode,
                "global_position",
                leapTarget,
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

        await ghoulNode
            .ToSignal(
                dash,
                "finished"
            );

        // -----------------------------
        // IMPACT POP
        // -----------------------------
        var hit =
            ghoulNode
            .CreateTween();

        hit.TweenProperty(
            ghoulNode,
            "scale",
            new Vector2(
                1.2f,
                1.2f
            ),
            0.05f
        );

        hit.TweenProperty(
            ghoulNode,
            "scale",
            Vector2.One,
            0.08f
        );

        await ghoulNode
            .ToSignal(
                hit,
                "finished"
            );

        // -----------------------------
        // RETURN
        // -----------------------------
        var returnPos =
            GhoulUiHelper
            .GetSlotGlobalPosition(
                ghoulId
            );

        if (returnPos == null)
            return;

        var back =
            ghoulNode
            .CreateTween();

        back
            .TweenProperty(
                ghoulNode,
                "global_position",
                returnPos.Value,
                0.18f
            )
            .SetTrans(
                Tween
                .TransitionType
                .Cubic
            )
            .SetEase(
                Tween
                .EaseType
                .In
            );

        await ghoulNode
            .ToSignal(
                back,
                "finished"
            );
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