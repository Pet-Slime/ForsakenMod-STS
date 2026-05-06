using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Combat;
using ForsakenMod.ForsakenModCode.Ghouls;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Helpers;

public static class GhoulUiHelper
{
    private static Control? _anchor;
    private static Player? _player;
    private static GhoulQueue? _queue;

    // -------------------------------------------------
    // FORMATION (UPDATED: ABOVE PLAYER, NOT BELOW)
    // -------------------------------------------------
    private static readonly Vector2[] FormationOffsets = new Vector2[]
    {
        new Vector2(120, -80),
        new Vector2(-300, -40),
        new Vector2(180, -30),
        new Vector2(-330, -50),
        new Vector2(20, -30),
    };

    // -------------------------------------------------
    // INIT
    // -------------------------------------------------
    public static void Init(Control root, Player player)
    {
        _player = player;

        _anchor = root.GetNodeOrNull<Control>("GhoulAnchor");

        if (_anchor == null)
        {
            GD.PrintErr("[GHOUL UI] GhoulAnchor not found!");
            return;
        }

        root.MouseFilter = Control.MouseFilterEnum.Ignore;

        var creature = player.Creature;
        _queue = GhoulComponent.GetOrCreate(creature);

        _queue.OnGhoulsChanged -= OnGhoulsChanged;
        _queue.OnGhoulsChanged += OnGhoulsChanged;

        Refresh(player);
    }

    private static void OnGhoulsChanged()
    {
        if (_player == null)
            return;

        Refresh(_player);
    }

    // -------------------------------------------------
    // REFRESH
    // -------------------------------------------------
    public static void Refresh(Player player)
    {
        if (_anchor == null)
            return;

        var queue = GhoulComponent.Get(player.Creature);
        if (queue == null)
        {
            Clear();
            return;
        }

        var ghouls = queue.Ghouls;

        var scene = GD.Load<PackedScene>(
            "res://ForsakenMod/scenes/creature_visuals/ghoul_entry.tscn"
        );

        var existing = _anchor.GetChildren().OfType<Control>().ToList();

        // -------------------------------
        // REMOVE missing
        // -------------------------------
        foreach (var entry in existing)
        {
            var id = entry.GetMeta("ghoul_id").AsString();

            if (!ghouls.Any(g => g.Id.ToString() == id))
            {
                entry.QueueFree();
            }
        }

        // -------------------------------
        // PLAYER POSITION (FIXED)
        // -------------------------------
        var playerNode = NCombatRoom.Instance?
            .GetCreatureNode(player.Creature);

        if (playerNode == null)
            return;

        // ✅ correct anchor (feet / ground)
        var basePos = playerNode.VfxSpawnPosition;

        // -------------------------------
        // ADD / UPDATE
        // -------------------------------
        for (int i = 0; i < ghouls.Count; i++)
        {
            var ghoul = ghouls[i];

            var entry = existing.FirstOrDefault(e =>
                e.GetMeta("ghoul_id").AsString() == ghoul.Id.ToString());

            bool isNew = entry == null;

            if (entry == null)
            {
                entry = scene.Instantiate<Control>();
                entry.SetMeta("ghoul_id", ghoul.Id.ToString());

                var visual = entry.GetNode<Control>("Visual");

                visual.Scale = new Vector2(0.8f, 0.8f);
                visual.Modulate = new Color(0.2f, 0.2f, 0.2f, 0f);

                _anchor.AddChild(entry);

                // spawn animation
                var spawn = visual.CreateTween();
                spawn.TweenProperty(visual, "modulate", Colors.White, 0.2f);
                spawn.TweenProperty(visual, "scale", Vector2.One, 0.2f);
            }

            // -------------------------------
            // UPDATE STACK TEXT
            // -------------------------------
            var visualNode = entry.GetNode<Control>("Visual");
            var label = visualNode.GetNodeOrNull<Label>("Label");

            if (label != null)
            {
                string newText = ghoul.Stacks.ToString();

                if (label.Text != newText)
                {
                    label.Text = newText;

                    var pop = label.CreateTween();
                    pop.TweenProperty(label, "scale", new Vector2(1.3f, 1.3f), 0.08f);
                    pop.TweenProperty(label, "scale", Vector2.One, 0.08f);
                }
            }

            // -------------------------------
            // POSITION (FIXED)
            // -------------------------------
            var offset = FormationOffsets[i % FormationOffsets.Length];

            // slight vertical stagger to prevent overlap
            offset.Y += i * 3f;

            var targetPos = basePos + offset;

            if (isNew)
            {
                entry.GlobalPosition = targetPos;
            }
            else
            {
                var tween = entry.CreateTween();
                tween.TweenProperty(entry, "global_position", targetPos, 0.15f);
            }

            // -------------------------------
            // DEPTH SORTING (FIXED)
            // -------------------------------
            entry.ZIndex = 1000 + (int)targetPos.Y;
        }
    }

    // -------------------------------------------------
    // ANIMATION ENTRY
    // -------------------------------------------------
    public static async Task AnimateGhoulAttack(Guid ghoulId)
    {
        if (_anchor == null)
            return;

        var entry = _anchor.GetChildren()
            .OfType<Control>()
            .FirstOrDefault(e =>
                e.GetMeta("ghoul_id").AsString() == ghoulId.ToString());

        if (entry == null)
            return;

        await AnimateLunge(entry);
    }

    // -------------------------------------------------
    // LUNGE
    // -------------------------------------------------
    private static async Task AnimateLunge(Control entry)
    {
        if (_player == null)
            return;

        await entry.ToSignal(entry.GetTree(), SceneTree.SignalName.ProcessFrame);
        await entry.ToSignal(entry.GetTree(), SceneTree.SignalName.ProcessFrame);
        await entry.ToSignal(entry.GetTree().CreateTimer(0.12f), SceneTreeTimer.SignalName.Timeout);

        if (!entry.IsInsideTree())
            return;

        var visual = entry.GetNode<Control>("Visual");

        var startPos = visual.GlobalPosition;

        // detach
        entry.RemoveChild(visual);
        entry.GetTree().CurrentScene.AddChild(visual);

        visual.GlobalPosition = startPos;

        entry.QueueFree();

        // -------------------------------
        // TARGET
        // -------------------------------
        Vector2 targetPos = startPos + new Vector2(400, 0);

        var combat = _player.Creature.CombatState;

        var enemy = combat?
            .GetOpponentsOf(_player.Creature)
            .FirstOrDefault(e => e.IsHittable);

        NCreature? targetNode = null;

        if (enemy != null)
        {
            var room = NCombatRoom.Instance;
            targetNode = room?.GetCreatureNode(enemy);

            if (targetNode != null)
                targetPos = targetNode.GlobalPosition;
        }

        // -------------------------------
        // DASH
        // -------------------------------
        var tween = visual.CreateTween();

        tween.TweenProperty(visual, "global_position", targetPos, 0.18f)
            .SetTrans(Tween.TransitionType.Cubic)
            .SetEase(Tween.EaseType.In);

        await visual.ToSignal(tween, "finished");

        // -------------------------------
        // HIT FLASH
        // -------------------------------
        if (targetNode != null)
        {
            var enemyVisual = targetNode.GetNodeOrNull<Node2D>("Visual");

            if (enemyVisual != null)
            {
                var flash = enemyVisual.CreateTween();
                flash.TweenProperty(enemyVisual, "modulate", new Color(1, 0.6f, 0.6f), 0.05f);
                flash.TweenProperty(enemyVisual, "modulate", Colors.White, 0.1f);
            }
        }

        // -------------------------------
        // IMPACT
        // -------------------------------
        var impact = visual.CreateTween();

        impact.TweenProperty(visual, "scale", new Vector2(1.3f, 1.3f), 0.08f);
        impact.TweenProperty(visual, "modulate:a", 0f, 0.15f);

        await visual.ToSignal(impact, "finished");

        visual.QueueFree();
    }

    // -------------------------------------------------
    private static void Clear()
    {
        if (_anchor == null)
            return;

        foreach (var child in _anchor.GetChildren())
            child.QueueFree();
    }
}