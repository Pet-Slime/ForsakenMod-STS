using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace ForsakenMod.ForsakenModCode.Relics;

public sealed class ForsakenPlagueRelicUpgraded : ForsakenModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner || !PlaguedHelper.CanGenerate(player))
            return;

        Flash();
        await PlaguedHelper.AddRandomPlague(player, PileType.Hand, upgrade: true);
    }
}
