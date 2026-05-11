using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenBloodStrikeCard
    : ForsakenModCard
{
    private int _bloodPlagues = 1;

    public ForsakenBloodStrikeCard()
        : base(
            2,
            CardType.Attack,
            CardRarity.Uncommon,
            TargetType.AllEnemies)
    {
    }

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new DamageVar(
                    16,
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
        // -----------------------------
        // ATTACK ALL
        // -----------------------------
        await DamageCmd
            .Attack(
                this.DynamicVars
                    .Damage
                    .BaseValue
            )
            .FromCard(this)
            .TargetingAllOpponents(
                this.CombatState
            )
            .WithHitFx(
                "vfx/vfx_attack_slash"
            )
            .Execute(ctx);

        var combat =
            this.CombatState;

        if (combat == null)
            return;

        // -----------------------------
        // CREATE BLOOD PLAGUES
        // -----------------------------
        for (
            int i = 0;
            i < _bloodPlagues;
            i++
        )
        {
            var bloodPlague =
                combat.CreateCard<
                    ForsakenBloodPlagueCard>(
                    this.Owner
                );

            await CardPileCmd
                .AddGeneratedCardToCombat(
                    bloodPlague,
                    PileType.Discard,
                    true
                );
        }
    }
    
    protected override HashSet<CardTag> CanonicalTags
    {
        get
        {
            return new HashSet<CardTag>
            {
                ForsakenTags.Blood
            };
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void
        OnUpgrade()
    {
        this.DynamicVars
            .Damage
            .UpgradeValueBy(4);

        _bloodPlagues = 2;
    }
}