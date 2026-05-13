using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Interfaces;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class
    ForsakenSiphonLifeCard
    : ForsakenModCard,
      IGoldGlowProvider
{
    public
        ForsakenSiphonLifeCard()
        : base(
            2,
            CardType.Attack,
            CardRarity.Rare,
            TargetType.AnyEnemy)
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
                new DamageVar(
                    11,
                    ValueProp.Move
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
                    CardKeyword
                        .Innate;
            }
        }
    }

    // -------------------------------------------------
    // RED GLOW
    // -------------------------------------------------
    protected override bool
        ShouldGlowRedInternal
    {
        get
        {
            var owner =
                this.Owner;

            return owner == null
                || !HasValidTarget(
                    owner
                );
        }
    }

    // -------------------------------------------------
    // GOLD GLOW
    // -------------------------------------------------
    public bool
        ShouldApplyGoldGlow(
            CardModel card)
    {
        var owner =
            this.Owner;

        if (
            owner == null
        )
        {
            return false;
        }

        var best =
            GetBestBloodCard(
                owner
            );

        if (
            best == null
        )
        {
            return false;
        }

        // Gold for premium hits
        return
            best
                .EnergyCost
                .GetResolved()
            >= 2;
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
            var owner =
                this.Owner;

            if (
                owner == null
            )
            {
                yield break;
            }

            var preview =
                GetPreviewBloodCard(
                    owner
                );

            if (
                preview == null
            )
            {
                yield break;
            }

            yield return
                HoverTipFactory
                    .FromCard(
                        preview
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
        // -----------------------------
        // DAMAGE
        // -----------------------------
        if (
            play.Target
            is
            {
                IsAlive: true
            } target
        )
        {
            await CreatureCmd
                .Damage(
                    ctx,
                    target,
                    this
                        .DynamicVars
                        .Damage,
                    this.Owner
                        .Creature,
                    this
                );
        }

        var owner =
            this.Owner;

        if (
            owner == null
        )
        {
            return;
        }

        // -----------------------------
        // FIND TARGET CARD
        // -----------------------------
        var targetCard =
            GetBestBloodCard(
                owner
            );

        if (
            targetCard == null
        )
        {
            return;
        }

        // -----------------------------
        // PLAY CARD
        // -----------------------------
        targetCard
            .ExhaustOnNextPlay =
                true;

        await CardCmd
            .AutoPlay(
                ctx,
                targetCard,
                null
            );
    }

    // -------------------------------------------------
    // PLAYABILITY
    // -------------------------------------------------
    public bool
        CanPlay(
            PlayerChoiceContext ctx)
    {
        var owner =
            this.Owner;

        if (
            owner == null
        )
        {
            return false;
        }

        return
            HasValidTarget(
                owner
            );
    }

    // -------------------------------------------------
    // HELPERS
    // -------------------------------------------------
    private static bool
        HasValidTarget(
            Player owner)
    {
        return
            PileType
                .Draw
                .GetPile(
                    owner
                )
                .Cards
                .Any(
                    c =>
                        c.Tags
                            .Contains(
                                ForsakenTags
                                    .Blood
                            )
                );
    }

    // Actual gameplay target
    private static CardModel?
        GetBestBloodCard(
            Player owner)
    {
        var bloodCards =
            PileType.Draw
                .GetPile(
                    owner
                )
                .Cards
                .Where(
                    c =>
                        c.Tags
                            .Contains(
                                ForsakenTags
                                    .Blood
                            )
                )
                .ToList();

        if (
            bloodCards.Count
            == 0
        )
        {
            return null;
        }

        int highestCost =
            bloodCards
                .Max(
                    c =>
                        c
                            .EnergyCost
                            .GetResolved()
                );

        var highest =
            bloodCards
                .Where(
                    c =>
                        c
                            .EnergyCost
                            .GetResolved()
                        ==
                        highestCost
                )
                .ToList();

        // Prefer upgraded
        var upgraded =
            highest
                .Where(
                    c =>
                        c
                            .IsUpgraded
                )
                .ToList();

        var pool =
            upgraded.Count > 0
                ? upgraded
                : highest;

        return owner
            .Creature
            .CombatState
            .RunState
            .Rng
            .CombatTargets
            .NextItem(
                pool
            );
    }

    // Stable preview for hover
    private static CardModel?
        GetPreviewBloodCard(
            Player owner)
    {
        return
            PileType
                .Draw
                .GetPile(
                    owner
                )
                .Cards
                .Where(
                    c =>
                        c.Tags
                            .Contains(
                                ForsakenTags
                                    .Blood
                            )
                )
                .OrderByDescending(
                    c =>
                        c
                            .EnergyCost
                            .GetResolved()
                )
                .ThenByDescending(
                    c =>
                        c
                            .IsUpgraded
                )
                .FirstOrDefault();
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
                4
            );
    }
}