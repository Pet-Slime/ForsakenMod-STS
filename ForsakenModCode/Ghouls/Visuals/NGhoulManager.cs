using System.Collections.Generic;
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace ForsakenMod.ForsakenModCode.Ghouls.Visuals;

public partial class NGhoulManager : Node2D
{
    private Creature _owner;
    private readonly List<NGhoul> _nodes = new();

    public void Initialize(Creature owner)
    {
        _owner = owner;
    }

    public override void _Process(double delta)
    {
        if (GetChildCount() == 0)
        {
            var label = new Label();
            label.Text = "TEST";
            label.Position = new Vector2(0, 0);

            AddChild(label);
        }
    }

    private void Sync(IReadOnlyList<GhoulModel> ghouls)
    {
        // Create
        while (_nodes.Count < ghouls.Count)
        {
            var node = new NGhoul();
            AddChild(node);
            _nodes.Add(node);
        }

        // Remove
        while (_nodes.Count > ghouls.Count)
        {
            var last = _nodes[^1];
            last.QueueFree();
            _nodes.RemoveAt(_nodes.Count - 1);
        }

        // Update
        for (int i = 0; i < ghouls.Count; i++)
        {
            var ghoul = ghouls[i];
            var node = _nodes[i];

            node.Position =
                new Vector2(
                    i * 36,
                    -60
                );

            node.SetStacks(
                ghoul.Stacks
            );

            node.SetMode(
                ghoul.Mode
            );
        }
    }
}