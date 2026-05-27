using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenInevitabilityCard
    : ForsakenModCard
{
    private const string
        TurnsKey =
            "Turns";

    private const int
        BaseBlock =
            3;

    private const int
        UpgradeBlock =
            1;

    public override bool
        GainsBlock
        => true;

    public
        ForsakenInevitabilityCard()
        : base(
            3,
            CardType.Skill,
            CardRarity.Rare,
            TargetType.Self)
    {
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
                new DynamicVar(
                    TurnsKey,
                    1
                );

            yield return
                new BlockVar(
                    BaseBlock,
                    ValueProp.Move
                );
        }
    }

    // -------------------------------------------------
    // HOVER
    // -------------------------------------------------
    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            yield return
                HoverTipFactory
                    .Static(
                        StaticHoverTip
                            .Block
                    );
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

        // ------------------
        // COUNT CREATED
        // ------------------
        int createdCards =
            CombatManager
                .Instance
                .History
                .Entries
                .OfType<
                    CardGeneratedEntry>()
                .Count(
                    c =>
                        c.Actor
                            .Player
                        ==
                        this.Owner
                        &&
                        c.GeneratedByPlayer
                );

        if (
            createdCards
            <= 0
        )
        {
            return;
        }

        // ------------------
        // BLOCK TOTAL
        // ------------------
        decimal blockAmount =
            createdCards
            *
            this
                .DynamicVars
                .Block
                .BaseValue;

        // ------------------
        // GAIN BLOCK
        // ------------------
        decimal gained =
            await CreatureCmd
                .GainBlock(
                    creature,
                    blockAmount,
                    ValueProp.Move,
                    play
                );

        // ------------------
        // NEXT TURN
        // ------------------
        (
            await PowerCmd
                .Apply<
                    ForsakenInevitabilityPower>(
                    creature,
                    this
                        .DynamicVars[
                            TurnsKey
                        ]
                        .BaseValue,
                    creature,
                    this
                )
        )
        ?.SetBlock(
            gained
        );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars
            .Block
            .UpgradeValueBy(
                UpgradeBlock
            );
    }
}