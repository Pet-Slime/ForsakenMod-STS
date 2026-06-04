using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.DynamicVars;
using Godot;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenCloakOfShadowsCard
    : ForsakenModCard
{
    public override bool
        GainsBlock
        => true;

    public
        ForsakenCloakOfShadowsCard()
        : base(
            cost: 4,
            type: CardType.Skill,
            rarity: CardRarity.Uncommon,
            target: TargetType.Self)
    {
    }

    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override
        IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {
            yield return
                CardKeyword.Sly;

            if (
                this.IsUpgraded
            )
            {
                yield return
                    CardKeyword.Retain;
            }
        }
    }

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new CostBlockVar();
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task
        OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    
    {

        var creature =
            this.Owner
                ?.Creature;

        if (
            creature == null
        )
        {
            return;
        }

        int block =
            this
                .EnergyCost
                .GetWithModifiers(
                    CostModifiers.All
                )
            * 2;
        GD.Print(
            $"[CLOAK] Block = {block}"
        );
        decimal gained =
            await CreatureCmd
                .GainBlock(
                    creature,
                    block,
                    ValueProp.Move,
                    play
                );

    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
    }
}