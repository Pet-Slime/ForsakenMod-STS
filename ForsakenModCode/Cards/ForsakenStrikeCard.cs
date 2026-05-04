using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Cards
{
    public class ForsakenStrikeCard : ForsakenModCard
    {
        private const int Damage = 6;
        private const int UpgradeDamage = 3;

        public ForsakenStrikeCard()
            : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
        {
        }

        protected override HashSet<CardTag> CanonicalTags =>
            new HashSet<CardTag>
            {
                CardTag.Strike
            };

        protected override IEnumerable<DynamicVar> CanonicalVars
        {
            get
            {
                yield return new DamageVar(Damage, ValueProp.Move);
            }
        }

        protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
        {
            await CreatureCmd.Damage(
                ctx,
                play.Target,
                this.DynamicVars.Damage,
                this);
            {
                if (play.Target == null)
                    return;

                await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                    .FromCard(this)
                    .Targeting(play.Target)
                    .WithHitFx("vfx/vfx_attack_slash")
                    .Execute(ctx);
            }
        }

        protected override void OnUpgrade()
        {
            this.DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
        }
    }
}