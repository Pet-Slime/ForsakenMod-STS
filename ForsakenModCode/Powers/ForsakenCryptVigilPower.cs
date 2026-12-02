using ForsakenMod.ForsakenModCode.Extensions;
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace ForsakenMod.ForsakenModCode.Powers;

public sealed class ForsakenCryptVigilPower : ForsakenModPower
{
    public override string CustomPackedIconPath => "death_aura_power.png".PowerImagePath();
    public override string CustomBigIconPath => "forsaken_death_aura_power.png".BigPowerImagePath();
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.Raise, ForsakenHoverTips.Ghoul];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player.Creature != Owner || !Owner.IsAlive)
            return;

        var queue = GhoulComponent.GetOrCreate(Owner);
        if (queue.Ghouls.Count >= queue.Capacity)
            return;

        Flash();
        await RaiseHelper.Raise(Owner, context, Amount);
    }
}
