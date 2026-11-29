using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Relics;

public sealed class ForsakenPlagueRelic : ForsakenModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override RelicModel GetUpgradeReplacement() => ModelDb.Relic<ForsakenPlagueRelicUpgraded>();

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner || player.PlayerCombatState?.TurnNumber is not int turn
            || turn % 2 != 1 || !PlaguedHelper.CanGenerate(player))
            return;

        Flash();
        await PlaguedHelper.AddRandomPlague(player, PileType.Hand);
    }
}
