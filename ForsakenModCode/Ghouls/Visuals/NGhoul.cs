using Godot;

namespace ForsakenMod.ForsakenModCode.Ghouls.Visuals;

public partial class NGhoul : Node2D
{
    private Label _label;

    public override void _Ready()
    {
        _label = new Label
        {
            Text = "0",
            Scale = new Vector2(1.2f, 1.2f)
        };

        AddChild(_label);
    }

    public void SetStacks(int value)
    {
        if (_label != null)
            _label.Text = value.ToString();
    }
}