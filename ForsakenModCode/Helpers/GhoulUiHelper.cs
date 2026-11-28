using System;
using System.Linq;
using System.Collections.Generic;
using Godot;

using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;

using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.Helpers;

public sealed class GhoulUiHelper
{
    private readonly Node2D? _root;
    private readonly Player _player;
    private GhoulQueue? _queue;

    private readonly Node2D? _slotLayer;
    private readonly Node2D? _ghoulLayer;

    private static PackedScene? _ghoulScene;

    private readonly List<Node2D>
        _slots = new();

    private int _lastCapacity = -1;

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

    private bool ValidateCore()
    {
        return IsValid(_root)
            && IsValid(_slotLayer)
            && IsValid(_ghoulLayer);
    }
// -------------------------------------------------
// FIND GHOUL ANCHOR
// -------------------------------------------------
    internal static Node2D?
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
            in root.GetChildren()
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
    // -------------------------------------------------
    // INIT
    // -------------------------------------------------
    public GhoulUiHelper(Player player, NCreature creature)
    {
        _player = player;
        _root = FindGhoulAnchor(creature);
        if (_root == null)
            return;

        _slotLayer = new Node2D { Name = "SlotLayer", ZIndex = 1 };
        _ghoulLayer = new Node2D { Name = "GhoulLayer", ZIndex = 2 };
        _root.AddChild(_slotLayer);
        _root.AddChild(_ghoulLayer);
        UpdateBinding();
    }

    public void UpdateBinding()
    {
        var queue = GhoulComponent.Get(_player.Creature);
        if (queue == _queue)
            return;

        Unbind();
        _queue = queue;
        if (_queue != null)
        {
            _queue.OnGhoulsChanged += Refresh;
            Refresh();
        }
    }

    public void Unbind()
    {
        if (_queue != null)
            _queue.OnGhoulsChanged -= Refresh;
        _queue = null;
    }

    private void Refresh()
    {
        if (!ValidateCore())
            return;

        var queue = _queue;

        if (queue == null)
            return;

        // -----------------------------
        // REBUILD SLOTS
        // -----------------------------
        if (
            _lastCapacity
            != queue.Capacity
        )
        {
            BuildSlots(
                queue.Capacity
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
            .Where(n => !n.IsQueuedForDeletion() && !n.HasMeta(GhoulAnimationHelper.LeavingMeta)
                && n.HasMeta("ghoul_id"))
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
                // -----------------------------
                // START UNDERGROUND
                // -----------------------------
                node.Position =
                    target
                    + new Vector2(
                        0,
                        100
                    );

                node.Modulate =
                    Colors.Black;

                node.Scale =
                    new Vector2(
                        0.85f,
                        0.85f
                    );

                // -----------------------------
                // RISE FROM GROUND
                // -----------------------------
                var tween =
                    node.CreateTween();

                tween
                    .SetParallel(
                        true
                    );

                tween
                    .TweenProperty(
                        node,
                        "position",
                        target,
                        0.35f
                    );

                tween
                    .TweenProperty(
                        node,
                        "modulate",
                        Colors.White,
                        0.35f
                    );

                tween
                    .TweenProperty(
                        node,
                        "scale",
                        Vector2.One,
                        0.25f
                    );
            }
            else
            {
                node.CreateTween()
                    .TweenProperty(
                        node,
                        "position",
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

// -----------------------------
// MODE TINT
// -----------------------------
            switch (
                ghoul.Mode
            )
            {
                case GhoulMode
                    .Poisoned:

                    node.Modulate =
                        new Color(
                            0.45f,
                            1f,
                            0.45f
                        );

                    break;

                case GhoulMode
                    .Plagued:

                    node.Modulate =
                        new Color(
                            0.8f,
                            0.45f,
                            1f
                        );

                    break;

                default:

                    node.Modulate =
                        Colors.White;

                    break;
            }
        }

        UpdateSlotVisuals(
            queue.Ghouls.Count
        );
    }

    // -------------------------------------------------
    // BUILD SLOTS
    // -------------------------------------------------
    private void BuildSlots(
        int capacity)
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

        for (
            int i = 0;
            i < leftCount;
            i++
        )
        {
            var slot =
                CreateSlot(
                    texture,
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

        for (
            int i = 0;
            i < rightCount;
            i++
        )
        {
            var slot =
                CreateSlot(
                    texture,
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
        float baseX,
        int index,
        int count,
        float verticalSpacing,
        float baseY,
        float stagger)
    {
        var slot =
            new Node2D();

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

        if (
            index
            == count / 2
        )
        {
            x += stagger;
        }

        slot.Position =
            new Vector2(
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
                    )
            };

        slot.AddChild(
            sprite
        );

        return slot;
    }

// -------------------------------------------------
// SLOT VISUALS
// -------------------------------------------------
    private void UpdateSlotVisuals(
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
}
