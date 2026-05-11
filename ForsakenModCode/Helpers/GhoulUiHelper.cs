using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Rooms;

using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class GhoulUiHelper
{
    private static Node2D? _root;
    private static Player? _player;

    private static Node2D? _slotLayer;
    private static Node2D? _ghoulLayer;

    private static PackedScene? _ghoulScene;

    private static readonly List<Node2D>
        _slots = new();

    private static int _lastCapacity = -1;

    // -------------------------------------------------
    // VALIDATION
    // -------------------------------------------------
    private static bool IsValid(
        Node? node)
    {
        return node != null
            && GodotObject
                .IsInstanceValid(
                    node
                );
    }

    private static bool ValidateCore()
    {
        return IsValid(_root)
            && IsValid(_slotLayer)
            && IsValid(_ghoulLayer)
            && _player != null;
    }

    // -------------------------------------------------
    // INIT
    // -------------------------------------------------
    public static void InitWorld(
        Node2D root,
        Player player)
    {
        _root = root;
        _player = player;

        if (!IsValid(_root))
            return;

        // -----------------------------
        // CLEAN OLD
        // -----------------------------
        _root.GetNodeOrNull(
            "SlotLayer"
        )?.QueueFree();

        _root.GetNodeOrNull(
            "GhoulLayer"
        )?.QueueFree();

        // -----------------------------
        // ROOT / LAYERS
        // -----------------------------
        _root.ZIndex = 5;

        _slotLayer =
            new Node2D
            {
                Name = "SlotLayer",
                ZIndex = 6
            };

        _ghoulLayer =
            new Node2D
            {
                Name = "GhoulLayer",
                ZIndex = 7
            };

        _root.AddChild(
            _slotLayer
        );

        _root.AddChild(
            _ghoulLayer
        );

        // -----------------------------
        // BIND QUEUE
        // -----------------------------
        var queue =
            GhoulComponent
            .GetOrCreate(
                player.Creature
            );

        queue.OnGhoulsChanged
            -= OnChanged;

        queue.OnGhoulsChanged
            += OnChanged;

        _slots.Clear();
        _lastCapacity = -1;

        Refresh();
    }

    private static void OnChanged()
    {
        Refresh();
    }

    // -------------------------------------------------
    // REFRESH
    // -------------------------------------------------
    public static void Refresh()
    {
        if (!ValidateCore())
            return;

        var queue =
            GhoulComponent.Get(
                _player!.Creature
            );

        if (queue == null)
            return;

        // -----------------------------
        // PLAYER POS
        // -----------------------------
        var playerNode =
            NCombatRoom.Instance?
            .GetCreatureNode(
                _player.Creature
            );

        if (!IsValid(playerNode))
            return;

        var basePos =
            playerNode!.GlobalPosition
            + new Vector2(
                0,
                80
            );

        // -----------------------------
        // REBUILD SLOTS
        // -----------------------------
        if (
            _lastCapacity
            != queue.Capacity
        )
        {
            BuildSlots(
                queue.Capacity,
                basePos
            );

            _lastCapacity =
                queue.Capacity;
        }

        // -----------------------------
        // LOAD GHOUL SCENE
        // -----------------------------
        if (_ghoulScene == null)
        {
            _ghoulScene =
                GD.Load<PackedScene>(
                    "res://ForsakenMod/scenes/creature_visuals/ghoul_entry.tscn"
                );
        }

        if (_ghoulScene == null)
            return;

        var existing =
            _ghoulLayer!
            .GetChildren()
            .OfType<Node2D>()
            .Where(n =>
                n.HasMeta(
                    "ghoul_id"
                ))
            .ToList();

        // -----------------------------
        // REMOVE DEAD
        // -----------------------------
        foreach (
            var node
            in existing.ToList()
        )
        {
            var id =
                node.GetMeta(
                    "ghoul_id"
                ).AsString();

            if (
                !queue.Ghouls.Any(
                    g =>
                        g.Id
                        .ToString()
                        == id
                )
            )
            {
                node.QueueFree();

                existing.Remove(
                    node
                );
            }
        }

        // -----------------------------
        // ADD / UPDATE
        // -----------------------------
        for (
            int i = 0;
            i < queue.Ghouls.Count;
            i++
        )
        {
            if (
                i >= _slots.Count
            )
                break;

            var ghoul =
                queue.Ghouls[i];

            var id =
                ghoul.Id
                .ToString();

            var node =
                existing
                .FirstOrDefault(
                    n =>
                        n.GetMeta(
                            "ghoul_id"
                        )
                        .AsString()
                        == id
                );

            bool isNew =
                node == null;

            if (node == null)
            {
                node =
                    _ghoulScene
                    .Instantiate<Node2D>();

                node.SetMeta(
                    "ghoul_id",
                    id
                );

                node.ZIndex = 7;

                _ghoulLayer
                    .AddChild(
                        node
                    );
            }

            var target =
                _slots[i]
                .Position;

            if (isNew)
            {
                node.GlobalPosition =
                    target;
            }
            else
            {
                node.CreateTween()
                    .TweenProperty(
                        node,
                        "global_position",
                        target,
                        0.15f
                    );
            }

            var label =
                node.GetNodeOrNull<
                    Label>(
                    "Visual/Label"
                );

            if (label != null)
            {
                label.Text =
                    ghoul.Stacks
                    .ToString();
            }
        }

        UpdateSlotVisuals(
            queue.Ghouls.Count
        );
    }

    // -------------------------------------------------
    // BUILD SLOTS
    // -------------------------------------------------
    private static void BuildSlots(
        int capacity,
        Vector2 basePos)
    {
        foreach (
            var child
            in _slotLayer!
            .GetChildren()
        )
        {
            child.QueueFree();
        }

        _slots.Clear();

        var texture =
            GD.Load<Texture2D>(
                "res://ForsakenMod/images/ghoulslot.png"
            );

        const float sideSpacingX =
            190f;

        const float verticalSpacing =
            100f;

        const float baseY =
            -100f;

        const float stagger =
            125f;

        int leftCount =
            capacity / 2;

        int rightCount =
            capacity
            - leftCount;

        // -----------------------------
        // LEFT SIDE
        // -----------------------------
        for (
            int i = 0;
            i < leftCount;
            i++
        )
        {
            var slot =
                CreateSlot(
                    texture,
                    basePos,
                    -sideSpacingX,
                    i,
                    leftCount,
                    verticalSpacing,
                    baseY,
                    -stagger
                );

            _slotLayer
                .AddChild(
                    slot
                );

            _slots.Add(
                slot
            );
        }

        // -----------------------------
        // RIGHT SIDE
        // -----------------------------
        for (
            int i = 0;
            i < rightCount;
            i++
        )
        {
            var slot =
                CreateSlot(
                    texture,
                    basePos,
                    sideSpacingX,
                    i,
                    rightCount,
                    verticalSpacing,
                    baseY,
                    stagger
                );

            _slotLayer
                .AddChild(
                    slot
                );

            _slots.Add(
                slot
            );
        }
    }

    // -------------------------------------------------
    // CREATE SLOT
    // -------------------------------------------------
    private static Node2D CreateSlot(
        Texture2D texture,
        Vector2 basePos,
        float baseX,
        int index,
        int count,
        float verticalSpacing,
        float baseY,
        float stagger)
    {
        var slot =
            new Node2D
            {
                ZIndex = 6
            };

        float startY =
            -((count - 1)
            * verticalSpacing)
            / 2f;

        float y =
            startY
            + (index
            * verticalSpacing);

        float x =
            baseX;

        // center stagger
        if (
            index
            == count / 2
        )
        {
            x += stagger;
        }

        slot.Position =
            basePos
            + new Vector2(
                x,
                baseY + y
            );

        var sprite =
            new Sprite2D
            {
                Texture =
                    texture,

                Centered =
                    true,

                Scale =
                    new Vector2(
                        0.5f,
                        0.5f
                    ),

                Modulate =
                    new Color(
                        1,
                        1,
                        1,
                        0.35f
                    ),

                ZIndex =
                    -48
            };

        slot.AddChild(
            sprite
        );

        return slot;
    }

    // -------------------------------------------------
    // SLOT VISUALS
    // -------------------------------------------------
    private static void UpdateSlotVisuals(
        int activeCount)
    {
        for (
            int i = 0;
            i < _slots.Count;
            i++
        )
        {
            var sprite =
                _slots[i]
                .GetChildOrNull<
                    Sprite2D>(0);

            if (sprite == null)
                continue;

            sprite.Modulate =
                i < activeCount
                    ? new Color(
                        1,
                        1,
                        1,
                        0.9f
                    )
                    : new Color(
                        1,
                        1,
                        1,
                        0.35f
                    );
        }
    }

    // -------------------------------------------------
    // SLOT LOOKUP
    // -------------------------------------------------
    public static Vector2?
        GetSlotPosition(
            Guid ghoulId)
    {
        if (_player == null)
            return null;

        var queue =
            GhoulComponent.Get(
                _player.Creature
            );

        if (queue == null)
            return null;

        int index =
            queue.Ghouls
            .ToList()
            .FindIndex(
                g =>
                    g.Id
                    == ghoulId
            );

        if (
            index < 0
            || index >= _slots.Count
        )
        {
            return null;
        }

        return _slots[index]
            .Position;
    }

    // -------------------------------------------------
    // ATTACK ANIM
    // -------------------------------------------------
    public static async Task
        AnimateGhoulAttack(
            Guid ghoulId)
    {
        if (!IsValid(_ghoulLayer))
            return;

        var node =
            _ghoulLayer!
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

        if (!IsValid(node))
            return;

        var start =
            node!.GlobalPosition;

        var tween =
            node.CreateTween();

        tween.TweenProperty(
            node,
            "global_position",
            start
            + new Vector2(
                250,
                0
            ),
            0.12f
        );

        await node.ToSignal(
            tween,
            "finished"
        );

        var back =
            node.CreateTween();

        back.TweenProperty(
            node,
            "global_position",
            start,
            0.15f
        );

        await node.ToSignal(
            back,
            "finished"
        );
    }
}