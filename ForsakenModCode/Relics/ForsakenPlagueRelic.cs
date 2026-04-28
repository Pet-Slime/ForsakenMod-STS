using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Relics;


public class ForsakenPlagueRelic : ForsakenModRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override async Task BeforeCombatStart()
    {
        if (this.Owner == null)
            return;

        this.Flash();

        await PlaguedHelper.AddRandomPlagueToHand(this);
    }
}