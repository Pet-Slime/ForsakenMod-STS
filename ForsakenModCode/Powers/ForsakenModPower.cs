using BaseLib.Abstracts;
using BaseLib.Extensions;
using ForsakenMod.ForsakenModCode.Extensions;
using Godot;

namespace ForsakenMod.ForsakenModCode.Powers;

public abstract class ForsakenModPower : CustomPowerModel
{
    //Loads from ForsakenMod/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}