using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.Powers;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenDarkWhispersCard
    : ForsakenModCard
{
    private const int
        BaseEmpower =
            1;

    private const int
        UpgradeEmpower =
            1;

    public
        ForsakenDarkWhispersCard()
        : base(
            cost: 2,
            type: CardType.Skill,
            rarity: CardRarity.Uncommon,
            target: TargetType.Self)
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
                    "Empower",
                    BaseEmpower
                );
        }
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
                ForsakenKeywords
                    .Empower;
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

        var owner =
            this.Owner;

        if (
            creature == null
            ||
            owner == null
        )
        {
            return;
        }

        // ------------------
        // APPLY POWER
        // ------------------
        await PowerCmd
            .Apply<
                ForsakenDarkWhispersPower>(
                creature,
                1,
                creature,
                this
            );

        // ------------------
        // EMPOWER
        // ------------------
        int drawAmount =
            await DiscardValueHelper
                .DiscardAndSum(
                    ctx,
                    owner,
                    this
                        .DynamicVars[
                            "Empower"
                        ]
                        .IntValue,
                    this
                );

        // ------------------
        // DRAW X
        // ------------------
        if (
            drawAmount > 0
        )
        {
            await CardPileCmd
                .Draw(
                    ctx,
                    drawAmount,
                    owner
                );
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.EnergyCost.UpgradeBy(-1);
    }
}