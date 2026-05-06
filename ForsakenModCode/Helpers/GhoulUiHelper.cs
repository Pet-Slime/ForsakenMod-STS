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

    private static PackedScene? _ghoulScene;

    private static readonly Vector2[] FormationOffsets = new Vector2[]
    {
        new Vector2(120, -80),
        new Vector2(-120, -80),
        new Vector2(60, -40),
        new Vector2(-60, -40),
        new Vector2(0, -100),
    };

    // -------------------------------------------------
    // INIT (WORLD)
    // -------------------------------------------------
    public static void InitWorld(Node2D root, Player player)
    {
        _root = root;
        _player = player;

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
        if (_root == null || _player == null)
            return;

        var queue = GhoulComponent.Get(_player.Creature);
        if (queue == null)
            return;

        var ghouls = queue.Ghouls;

        // ------------------
        // LOAD SCENE (CACHED)
        // ------------------
        if (_ghoulScene == null)
        {
            _ghoulScene = GD.Load<PackedScene>(
                "res://ForsakenMod/scenes/creature_visuals/ghoul_entry.tscn"
            );
        }

        if (_ghoulScene == null)
            return;

        var existing = _root.GetChildren()
            .OfType<Node2D>()
            .ToList();

        // ------------------
        // REMOVE OLD
        // ------------------
        var toRemove = new List<Node2D>();

        foreach (var node in existing)
        {
            if (!node.HasMeta("ghoul_id"))
                continue;

            var id = node.GetMeta("ghoul_id").AsString();

            if (!ghouls.Any(g => g.Id.ToString() == id))
                toRemove.Add(node);
        }

        foreach (var node in toRemove)
        {
            node.QueueFree();
            existing.Remove(node);
        }

        var playerNode = NCombatRoom.Instance?
            .GetCreatureNode(_player.Creature);

        if (playerNode == null)
            return;

        var basePos = playerNode.VfxSpawnPosition;

        // ------------------
        // ADD / UPDATE
        // ------------------
        for (int i = 0; i < ghouls.Count; i++)
        {
            var ghoul = ghouls[i];
            var ghoulId = ghoul.Id.ToString();

            var node = existing.FirstOrDefault(n =>
                n.HasMeta("ghoul_id") &&
                n.GetMeta("ghoul_id").AsString() == ghoulId);

            bool isNew = node == null;

            if (node == null)
            {
                node = _ghoulScene.Instantiate<Node2D>();
                node.SetMeta("ghoul_id", ghoulId);

                _root.AddChild(node);
                existing.Add(node);
            }

            var offset = FormationOffsets[i % FormationOffsets.Length];
            offset.Y += i * 3f;

            var target = basePos + offset;

            if (isNew)
            {
                node.GlobalPosition = target;
            }
            else
            {
                var tween = node.CreateTween();
                tween.TweenProperty(node, "global_position", target, 0.15f);
            }

            // ------------------
            // LABEL UPDATE (FIXED)
            // ------------------
            var label = node.GetNodeOrNull<Label>("Visual/Label");
            if (label != null)
            {
                label.Text = ghoul.Stacks.ToString();
            }
        }
    }

    // -------------------------------------------------
    // ATTACK ANIMATION
    // -------------------------------------------------
    public static async Task AnimateGhoulAttack(Guid ghoulId)
    {
        if (_root == null)
            return;

        var entry = _root.GetChildren()
            .OfType<Node2D>()
            .FirstOrDefault(e =>
                e.HasMeta("ghoul_id") &&
                e.GetMeta("ghoul_id").AsString() == ghoulId.ToString());

        if (entry == null)
            return;

        var start = entry.GlobalPosition;
        var target = start + new Vector2(250, 0);

        var tween = entry.CreateTween();
        tween.TweenProperty(entry, "global_position", target, 0.12f);

        await entry.ToSignal(tween, "finished");

        entry.QueueFree();
    }
}