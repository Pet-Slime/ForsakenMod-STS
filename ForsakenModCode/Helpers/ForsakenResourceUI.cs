using Godot;
using ForsakenMod.ForsakenModCode.Helpers;

public partial class ForsakenResourceUI : Control
{
	public override void _Ready()
	{
		GD.Print("[UI] Ready");
		
		CallDeferred(nameof(DeferredInit));
	}

	private void DeferredInit()
	{
		GD.Print("[UI] Deferred Init");

		ForsakenUIHelper.Init(this);
	}
}
