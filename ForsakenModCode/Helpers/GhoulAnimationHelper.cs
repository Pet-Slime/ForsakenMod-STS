using Godot;
using System;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class GhoulAnimationHelper
{
    public static async Task PlayAttack(
        Guid ghoulId,
        Creature owner,
        int damage)
    {
        var room =
            NCombatRoom.Instance;

        if (room == null)
            return;

        // -------------------------------------------------
        // GET GHOUL NODE
        // -------------------------------------------------
        var ghoulNode =
            GetGhoulNode(
                ghoulId
            );

        if (
            ghoulNode == null
            || !GodotObject
                .IsInstanceValid(
                    ghoulNode
                )
        )
        {
            GD.PrintErr(
                $"[GHOUL] Missing node for {ghoulId}"
            );

            return;
        }

        var startPos =
            ghoulNode
            .GlobalPosition;

        // -------------------------------------------------
        // FIND TARGET
        // -------------------------------------------------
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

            if (
                targetNode != null
            )
            {
                targetPos =
                    targetNode
                    .GlobalPosition;
            }
        }

        // -------------------------------------------------
        // DASH
        // -------------------------------------------------
        var dash =
            ghoulNode
            .CreateTween();

        dash
            .TweenProperty(
                ghoulNode,
                "global_position",
                targetPos,
                0.22f
            )
            .SetTrans(
                Tween
                .TransitionType
                .Cubic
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

        // -------------------------------------------------
        // IMPACT
        // -------------------------------------------------
        GD.Print(
            $"[GHOUL] Impact | " +
            $"{ghoulId} | " +
            $"Damage={damage}"
        );

        // -------------------------------------------------
        // HIT SCALE
        // -------------------------------------------------
        var hit =
            ghoulNode
            .CreateTween();

        hit.TweenProperty(
            ghoulNode,
            "scale",
            new Vector2(
                1.15f,
                1.15f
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

        // -------------------------------------------------
        // RETURN
        // -------------------------------------------------
        var returnPos =
            GhoulUiHelper
            .GetSlotPosition(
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
    // FIND GHOUL NODE
    // -------------------------------------------------
    private static Node2D?
        GetGhoulNode(
            Guid ghoulId)
    {
        var ghoulLayer =
            GetGhoulLayer();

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
    // GET GHOUL LAYER
    // -------------------------------------------------
    private static Node2D?
        GetGhoulLayer()
    {
        var room =
            NCombatRoom.Instance;

        if (room == null)
            return null;

        var root =
            room
            .GetNodeOrNull<
                Node2D>(
                "GhoulWorld"
            );

        if (root == null)
            return null;

        return root
            .GetNodeOrNull<
                Node2D>(
                "GhoulLayer"
            );
    }
}