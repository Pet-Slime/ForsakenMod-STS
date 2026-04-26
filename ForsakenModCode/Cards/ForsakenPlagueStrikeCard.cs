using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenPlagueStrikeCard : ForsakenModCard
{
    private const int Damage = 8;
    private const int UpgradeDamage = 3;
    public override bool HasPlagued => true;
    
    
    public ForsakenPlagueStrikeCard()
        : base(
            1,
            CardType.Attack,
            CardRarity.Common,
            TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(Damage, ValueProp.Move);
        }
    }

    protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
    {
        if (play.Target != null)
        {
            await CreatureCmd.Damage(
                ctx,
                play.Target,
                this.DynamicVars.Damage,
                this.Owner.Creature,
                this);
        }

        await PlaguedHelper.AddRandomPlagueToHand(ctx, this);
    }

    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
    }
}