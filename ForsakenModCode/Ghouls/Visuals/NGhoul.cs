using Godot;

namespace ForsakenMod.ForsakenModCode.Ghouls.Visuals;
using ForsakenMod.ForsakenModCode.Ghouls;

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
    
    public void
        SetMode(
            GhoulMode mode)
    {
        if (
            _label == null
        )
        {
            return;
        }

        switch (
            mode
        )
        {
            case GhoulMode
                .Poisoned:

                _label
                        .Modulate =
                    new Color(
                        0.45f,
                        1f,
                        0.45f
                    );

                break;

            case GhoulMode
                .Plagued:

                _label
                        .Modulate =
                    new Color(
                        0.8f,
                        0.45f,
                        1f
                    );

                break;

            default:

                _label
                        .Modulate =
                    Colors
                        .White;

                break;
        }
    }
}