using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenCorpseExplodeCard
    : ForsakenModCard
{
    public
        ForsakenCorpseExplodeCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Common,
            TargetType.AllEnemies)
    {
    }

    // -------------------------------------------------
    // RAISE
    // -------------------------------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new RaiseDynamicVar(
                    4
                );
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
        var player =
            this.Owner;

        var creature =
            player
                ?.Creature;

        if (
            creature == null
        )
        {
            return;
        }

        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        int raise =
            (int)this
                .DynamicVars[
                    "Raise"
                ]
                .BaseValue;

        // -----------------------------
        // SUMMON GHOUL
        // -----------------------------
        await queue
            .Channel(
                new GhoulModel(
                    raise
                ),
                ctx
            );

        // -----------------------------
        // LET SUMMON FINISH
        // -----------------------------
        await Cmd
            .CustomScaledWait(
                0.25f,
                0.40f
            );

        // -----------------------------
        // CONSUME GHOULS
        // -----------------------------
        int total =
            await queue
                .ConsumeAllGhouls(
                    ctx
                );

        if (
            total <= 0
        )
        {
            return;
        }

        // -----------------------------
        // DAMAGE ALL
        // -----------------------------
        var enemies =
            creature
                .CombatState
                .GetOpponentsOf(
                    creature
                )
                .Where(
                    e =>
                        e.IsHittable
                )
                .ToList();

        foreach (
            var enemy
            in enemies
        )
        {
            await CreatureCmd
                .Damage(
                    ctx,
                    enemy,
                    total,
                    ValueProp.Unpowered,
                    creature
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
                "Raise"
            ]
            .UpgradeValueBy(
                3
            );
    }
}