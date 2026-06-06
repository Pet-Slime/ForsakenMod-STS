using Godot;
using ForsakenMod.ForsakenModCode.Helpers;

public partial class ForsakenResourceUI : Control
{
	public override void _Ready()
	{
		
		CallDeferred(nameof(DeferredInit));
	}

	private void DeferredInit()
	{

		ForsakenUIHelper.Init(this);
	}
}
