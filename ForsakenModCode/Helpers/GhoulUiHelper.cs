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

    private static readonly List<Node2D> _slots = new();
    private static int _lastCapacity = -1;

    // -------------------------------------------------
    // INIT
    // -------------------------------------------------
    public static void InitWorld(Node2D root, Player player)
    {
        _root = root;
        _player = player;

        // Create layers
        _slotLayer = new Node2D { Name = "SlotLayer" };
        _ghoulLayer = new Node2D { Name = "GhoulLayer" };

        _root.AddChild(_slotLayer);
        _root.AddChild(_ghoulLayer);

        var queue = GhoulComponent.GetOrCreate(player.Creature);

        queue.OnGhoulsChanged -= OnChanged;
        queue.OnGhoulsChanged += OnChanged;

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
        if (_root == null || _player == null || _ghoulLayer == null)
            return;

        var queue = GhoulComponent.Get(_player.Creature);
        if (queue == null)
            return;

        var ghouls = queue.Ghouls;

        // Load scene once
        if (_ghoulScene == null)
        {
            _ghoulScene = GD.Load<PackedScene>(
                "res://ForsakenMod/scenes/creature_visuals/ghoul_entry.tscn"
            );
        }

        if (_ghoulScene == null)
            return;

        var playerNode = NCombatRoom.Instance?
            .GetCreatureNode(_player.Creature);

        if (playerNode == null)
            return;

        var basePos = playerNode.GlobalPosition + new Vector2(0, 80);

        // ------------------
        // BUILD SLOTS (ONLY WHEN CAPACITY CHANGES)
        // ------------------
        if (_lastCapacity != queue.Capacity)
        {
            BuildSlots(queue.Capacity, basePos);
            _lastCapacity = queue.Capacity;
        }

        var existing = _ghoulLayer.GetChildren()
            .OfType<Node2D>()
            .Where(n => n.HasMeta("ghoul_id"))
            .ToList();

        // ------------------
        // REMOVE DEAD GHOULS
        // ------------------
        var toRemove = new List<Node2D>();

        foreach (var node in existing)
        {
            var id = node.GetMeta("ghoul_id").AsString();

            if (!ghouls.Any(g => g.Id.ToString() == id))
                toRemove.Add(node);
        }

        foreach (var node in toRemove)
        {
            node.QueueFree();
            existing.Remove(node);
        }

        // ------------------
        // ADD / UPDATE GHOULS
        // ------------------
        for (int i = 0; i < ghouls.Count; i++)
        {
            if (i >= _slots.Count)
                break;

            var ghoul = ghouls[i];
            var ghoulId = ghoul.Id.ToString();

            var node = existing.FirstOrDefault(n =>
                n.GetMeta("ghoul_id").AsString() == ghoulId);

            bool isNew = node == null;

            if (node == null)
            {
                node = _ghoulScene.Instantiate<Node2D>();
                node.SetMeta("ghoul_id", ghoulId);

                _ghoulLayer.AddChild(node);
                existing.Add(node);
            }

            var target = _slots[i].GlobalPosition;

            if (isNew)
            {
                node.GlobalPosition = target;
            }
            else
            {
                var tween = node.CreateTween();
                tween.TweenProperty(node, "global_position", target, 0.15f);
            }

            // Update label
            var label = node.GetNodeOrNull<Label>("Visual/Label");
            if (label != null)
            {
                label.Text = ghoul.Stacks.ToString();
            }
        }

        // ------------------
        // SLOT VISUAL UPDATE (optional polish)
        // ------------------
        UpdateSlotVisuals(ghouls.Count);
    }

    // -------------------------------------------------
    // BUILD SLOT ANCHORS
    // -------------------------------------------------
private static void BuildSlots(int capacity, Vector2 basePos)
{
    if (_slotLayer == null)
        return;

    foreach (var child in _slotLayer.GetChildren())
        child.QueueFree();

    _slots.Clear();

    var texture = GD.Load<Texture2D>(
        "res://ForsakenMod/images/ghoulslot.png"
    );

    float sideSpacingX = 210f;   // distance from player (left/right)
    float verticalSpacing = 100f; // distance between rows
    float baseY = -100f;           // ground offset (tune this)

    float staggerAmount = 125f; // ← how far to push middle ones

    int leftCount = capacity / 2;
    int rightCount = capacity - leftCount;

    // ------------------
    // LEFT SIDE
    // ------------------
    for (int i = 0; i < leftCount; i++)
    {
        var slot = new Node2D();

        float startY = -((leftCount - 1) * verticalSpacing) / 2f;
        float y = startY + (i * verticalSpacing);

        float x = -sideSpacingX;

        // 👇 stagger middle slot
        if (i == leftCount / 2)
        {
            x -= staggerAmount;
        }

        slot.GlobalPosition = basePos + new Vector2(x, baseY + y);

        var sprite = new Sprite2D
        {
            Texture = texture,
            Scale = new Vector2(0.5f, 0.5f),
            Modulate = new Color(1, 1, 1, 0.4f)
        };

        slot.AddChild(sprite);

        _slotLayer.AddChild(slot);
        _slots.Add(slot);
    }

    // ------------------
    // RIGHT SIDE
    // ------------------
    for (int i = 0; i < rightCount; i++)
    {
        var slot = new Node2D();

        float startY = -((rightCount - 1) * verticalSpacing) / 2f;
        float y = startY + (i * verticalSpacing);

        float x = sideSpacingX;

        // 👇 stagger middle slot
        if (i == rightCount / 2)
        {
            x += staggerAmount;
        }

        slot.GlobalPosition = basePos + new Vector2(x, baseY + y);

        var sprite = new Sprite2D
        {
            Texture = texture,
            Scale = new Vector2(0.5f, 0.5f),
            Modulate = new Color(1, 1, 1, 0.4f)
        };

        slot.AddChild(sprite);

        _slotLayer.AddChild(slot);
        _slots.Add(slot);
    }
}

    // -------------------------------------------------
    // OPTIONAL SLOT VISUAL FEEDBACK
    // -------------------------------------------------
    private static void UpdateSlotVisuals(int activeCount)
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            var sprite = _slots[i].GetChildOrNull<Sprite2D>(0);
            if (sprite == null)
                continue;

            if (i < activeCount)
                sprite.Modulate = new Color(1, 1, 1, 0.9f); // occupied
            else
                sprite.Modulate = new Color(1, 1, 1, 0.35f); // empty
        }
    }

    // -------------------------------------------------
    // GET SLOT POSITION (for animation)
    // -------------------------------------------------
    public static Vector2? GetSlotPosition(Guid ghoulId)
    {
        if (_ghoulLayer == null)
            return null;

        var node = _ghoulLayer.GetChildren()
            .OfType<Node2D>()
            .FirstOrDefault(n =>
                n.HasMeta("ghoul_id") &&
                n.GetMeta("ghoul_id").AsString() == ghoulId.ToString());

        return node?.GlobalPosition;
    }

    // -------------------------------------------------
    // OPTIONAL ATTACK ANIMATION (kept simple)
    // -------------------------------------------------
    public static async Task AnimateGhoulAttack(Guid ghoulId)
    {
        if (_ghoulLayer == null)
            return;

        var node = _ghoulLayer.GetChildren()
            .OfType<Node2D>()
            .FirstOrDefault(n =>
                n.HasMeta("ghoul_id") &&
                n.GetMeta("ghoul_id").AsString() == ghoulId.ToString());

        if (node == null)
            return;

        var start = node.GlobalPosition;
        var target = start + new Vector2(250, 0);

        var tween = node.CreateTween();
        tween.TweenProperty(node, "global_position", target, 0.12f);

        await node.ToSignal(tween, "finished");

        var back = node.CreateTween();
        back.TweenProperty(node, "global_position", start, 0.15f);

        await node.ToSignal(back, "finished");
    }
}