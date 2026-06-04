using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class
    ForsakenBloodScytheCard
    : ForsakenModCard
{
    private int
        _bloodPlagues =
            2;

    public
        ForsakenBloodScytheCard()
        : base(
            2,
            CardType.Attack,
            CardRarity.Uncommon,
            TargetType.AllEnemies)
    {
    }

    // -------------------------------------------------
    // TAGS
    // -------------------------------------------------
    protected override
        HashSet<CardTag>
        CanonicalTags
        =>
        new()
        {
            ForsakenTags
                .Blood
        };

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
                new DamageVar(
                    15,
                    ValueProp.Move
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
        var combat =
            this.CombatState;

        var owner =
            this.Owner;

        if (
            combat == null
        )
        {
            return;
        }
        // -----------------------------
        // DAMAGE ALL ENEMIES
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
            .TargetingAllOpponents(
                combat
            )
            .WithHitFx(
                "vfx/vfx_attack_slash"
            )
            .Execute(
                ctx
            );

        // -----------------------------
        // CREATE BLOOD PLAGUES
        // -----------------------------
        var previews =
            new List<CardPileAddResult>();

        for (
            int i = 0;
            i < _bloodPlagues;
            i++
        )
        {
            var bloodPlague =
                combat
                    .CreateCard<
                        ForsakenBloodPlagueCard>(
                        owner
                    );

            if (
                this.IsUpgraded
            )
            {
                CardCmd
                    .Upgrade(
                        bloodPlague
                    );
            }

            var result =
                await CardPileCmd
                    .AddGeneratedCardToCombat(
                        bloodPlague,
                        PileType.Discard,
                        bloodPlague.Owner
                    );

            previews
                .Add(
                    result
                );
        }

        // -----------------------------
        // SHOW PREVIEW
        // -----------------------------
        CardCmd
            .PreviewCardPileAdd(
                previews
            );

        // -----------------------------
        // PAUSE
        // -----------------------------
        await Cmd
            .CustomScaledWait(
                1.25f,
                1.75f
            );
    }

    // -------------------------------------------------
    // HOVER PREVIEW
    // -------------------------------------------------
    protected override
        IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            var combat =
                this.CombatState;

            var owner =
                this.Owner;

            if (
                combat == null
            )
            {
                yield break;
            }

            var bloodPlague =
                combat
                    .CreateCard<
                        ForsakenBloodPlagueCard>(
                        owner
                    );

            if (
                this.IsUpgraded
            )
            {
                CardCmd
                    .Upgrade(
                        bloodPlague
                    );
            }

            yield return
                HoverTipFactory
                    .FromCard(
                        bloodPlague
                    );
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this
            .DynamicVars
            .Damage
            .UpgradeValueBy(
                4
            );

        _bloodPlagues =
            3;
    }
}