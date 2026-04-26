using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Extensions;
using Godot;

namespace ForsakenMod.ForsakenModCode.Relics;

[Pool(typeof(ForsakenModRelicPool))]
public abstract class ForsakenModRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}