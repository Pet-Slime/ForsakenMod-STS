using Godot;
using ForsakenMod.ForsakenModCode.Helpers;

public partial class ForsakenResourceUI : Control
{
	public override void _Ready()
	{
		GD.Print("[UI] Ready");

		ForsakenUIHelper.Init(this);
		
	}
}
