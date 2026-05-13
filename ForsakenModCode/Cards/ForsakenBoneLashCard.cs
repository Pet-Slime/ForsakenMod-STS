using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenBoneLashCard
    : ForsakenModCard
{
    public
        ForsakenBoneLashCard()
        : base(
            0,
            CardType.Attack,
            CardRarity.Common,
            TargetType.AnyEnemy)
    {
    }

    // -------------------------------------------------
    // BLOCK SUPPORT
    // -------------------------------------------------
    public override bool
        GainsBlock
        => true;

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override
        IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            // Damage
            yield return
                new DamageVar(
                    6,
                    ValueProp.Move
                );

            // Block
            yield return
                new BlockVar(
                    8,
                    ValueProp.Move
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
        if (
            play.Target
            is not
            {
                IsAlive: true
            } target
        )
        {
            return;
        }

        // -----------------------------
        // CHECK DEBUFF FIRST
        // -----------------------------
        bool hasDebuff =
            target
                .Powers
                .Any(
                    p =>
                        p.Type
                        == PowerType
                            .Debuff
                );

        // -----------------------------
        // DAMAGE
        // -----------------------------
        await DamageCmd
            .Attack(
                this
                    .DynamicVars
                    .Damage
                    .BaseValue
            )
            .FromCard(
                this
            )
            .Targeting(
                target
            )
            .WithHitFx(
                "vfx/vfx_attack_slash"
            )
            .Execute(
                ctx
            );

        // -----------------------------
        // BONUS BLOCK
        // -----------------------------
        if (
            !hasDebuff
        )
        {
            return;
        }

        await CreatureCmd
            .GainBlock(
                this.Owner
                    .Creature,
                this
                    .DynamicVars
                    .Block,
                play
            );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override
        void OnUpgrade()
    {
        this
            .DynamicVars
            .Damage
            .UpgradeValueBy(
                3
            );

        this
            .DynamicVars
            .Block
            .UpgradeValueBy(
                4
            );
    }
}