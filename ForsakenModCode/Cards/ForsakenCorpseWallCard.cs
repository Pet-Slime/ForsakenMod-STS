using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenCorpseWallCard : ForsakenModCard
{
    private const int BaseBlock = 11;
    private const int UpgradeBlock = 4;

    private const int RaiseAmount = 4;

    public ForsakenCorpseWallCard()
        : base(
            cost: 1,
            type: CardType.Skill,
            rarity: CardRarity.Common,
            target: TargetType.Self)
    {
    }

    // -------------------------------------------------
    // TAGS
    // -------------------------------------------------
    protected override HashSet<CardTag> CanonicalTags
    {
        get
        {
            return new HashSet<CardTag>
            {
                ForsakenTags.Ghoul
            };
        }
    }

    // -------------------------------------------------
    // BLOCK
    // -------------------------------------------------
    public override bool GainsBlock => true;

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new BlockVar(
                BaseBlock,
                ValueProp.Move
            );
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        // ------------------
        // BLOCK
        // ------------------
        await CreatureCmd.GainBlock(
            this.Owner.Creature,
            this.DynamicVars.Block,
            play
        );

        // ------------------
        // RAISE
        // ------------------
        var queue = GhoulComponent.GetOrCreate(
            this.Owner.Creature
        );

        await queue.Channel(
            new GhoulModel(RaiseAmount),
            ctx
        );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Block.UpgradeValueBy(
            UpgradeBlock
        );
    }
}