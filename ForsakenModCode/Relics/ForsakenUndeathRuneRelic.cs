using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Relics;

public sealed class ForsakenUndeathRuneRelic : ForsakenModRelic
{
    public override RelicRarity Rarity => RelicRarity.Shop;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new RaiseDynamicVar(4)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [ForsakenHoverTips.Raise, ForsakenHoverTips.Ghoul];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner || player.Creature is not { IsAlive: true, CombatState: not null } creature
            || CombatManager.Instance.IsOverOrEnding)
            return;

        Flash();
        await RaiseHelper.Raise(creature, context, DynamicVars[RaiseDynamicVar.Key].IntValue);
    }
}
