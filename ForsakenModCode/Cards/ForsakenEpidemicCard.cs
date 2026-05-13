using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenEpidemicCard
    : ForsakenModCard
{
    private const string
        NecroticKey =
            "Necrotic";

    private const string
        EbonKey =
            "Ebon";

    private const int
        UpgradeAmount =
            2;

    public
        ForsakenEpidemicCard()
        : base(
            0,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.AllEnemies)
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
                    NecroticKey,
                    4
                );

            yield return
                new DynamicVar(
                    EbonKey,
                    2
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
            if (
                this.IsUpgraded
            )
            {
                yield return
                    ForsakenKeywords
                        .Virulent;
            }
        }
    }

    // -------------------------------------------------
    // HOVER TIPS
    // -------------------------------------------------
    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            yield return
                HoverTipFactory
                    .FromPower<
                        NecroticPlaguePower>();

            yield return
                HoverTipFactory
                    .FromPower<
                        EbonPlaguePower>();
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override
        async Task OnPlay(
            PlayerChoiceContext ctx,
            CardPlay play)
    {
        var combat =
            this.CombatState;

        if (
            combat == null
        )
        {
            return;
        }

        var enemies =
            combat
                .GetOpponentsOf(
                    this.Owner
                        .Creature
                );

        foreach (
            var enemy
            in enemies
        )
        {
            if (
                enemy is not
                { IsAlive: true }
            )
            {
                continue;
            }

            await PowerCmd
                .Apply<
                    NecroticPlaguePower>(
                    enemy,
                    this
                        .DynamicVars[
                            NecroticKey
                        ]
                        .IntValue,
                    this.Owner
                        .Creature,
                    this
                );

            await PowerCmd
                .Apply<
                    EbonPlaguePower>(
                    enemy,
                    this
                        .DynamicVars[
                            EbonKey
                        ]
                        .IntValue,
                    this.Owner
                        .Creature,
                    this
                );
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override
        void OnUpgrade()
    {
        this
            .DynamicVars[
                NecroticKey
            ]
            .UpgradeValueBy(
                UpgradeAmount
            );

        this
            .DynamicVars[
                EbonKey
            ]
            .UpgradeValueBy(
                UpgradeAmount
            );
    }
}