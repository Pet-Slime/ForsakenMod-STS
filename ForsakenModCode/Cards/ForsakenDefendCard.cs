using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ForsakenMod.ForsakenModCode.Cards
{
    public class ForsakenDefendCard : ForsakenModCard
    {
        private const int Cost = 1;
        private const int Block = 5;
        private const int UpgradeBlock = 3;

        public ForsakenDefendCard()
            : base(Cost, CardType.Skill, CardRarity.Basic, TargetType.Self)
        {
        }

        public override bool GainsBlock => true;

        protected override HashSet<CardTag> CanonicalTags =>
            new HashSet<CardTag> { CardTag.Defend };

        protected override IEnumerable<DynamicVar> CanonicalVars
        {
            get
            {
                yield return new BlockVar(Block, ValueProp.Move);
            }
        }

        protected override async Task OnPlay(PlayerChoiceContext ctx, CardPlay play)
        {
            await CreatureCmd.GainBlock(
                this.Owner.Creature,
                this.DynamicVars.Block,
                play);
        }

        protected override void OnUpgrade()
        {
            this.DynamicVars.Block.UpgradeValueBy(UpgradeBlock);
        }
    }
}