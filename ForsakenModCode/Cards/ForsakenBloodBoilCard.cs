using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenBloodBoilCard : ForsakenModCard
{
    private const int BaseDamage = 6;
    private const int UpgradeDamage = 3;

    public ForsakenBloodBoilCard()
        : base(
            1,
            CardType.Attack,
            CardRarity.Uncommon,
            TargetType.AllEnemies)
    {
    }

    protected override HashSet<CardTag> CanonicalTags =>
        new()
        {
            ForsakenTags.Blood
        };

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(BaseDamage, ValueProp.Move);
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
        // INITIAL HIT
        // ------------------
        await HitAllEnemies(ctx);

        // ------------------
        // RESET TRACKER ONCE
        // ------------------
        VirulentTrackerHelper.Reset();

        // ------------------
        // CHAIN LOOP
        // ------------------
        while (true)
        {
            // DRAW
            await CardPileCmd.Draw(ctx, 1, this.Owner);

            // allow virulent autoplay to resolve
            await Cmd.CustomScaledWait(0.15f, 0.25f);

            int triggers = VirulentTrackerHelper.GetTriggers();

            if (triggers <= 0)
                break;

            // reset BEFORE processing
            VirulentTrackerHelper.Reset();

            // DAMAGE PER TRIGGER
            for (int i = 0; i < triggers; i++)
            {
                await HitAllEnemies(ctx);
            }

            await Cmd.CustomScaledWait(0.1f, 0.2f);
        }
    }

    // -------------------------------------------------
    // DAMAGE HELPER
    // -------------------------------------------------
    private async Task HitAllEnemies(PlayerChoiceContext ctx)
    {
        if (this.CombatState == null)
            return;

        foreach (var enemy in this.CombatState.HittableEnemies)
        {
            await CreatureCmd.Damage(
                ctx,
                enemy,
                this.DynamicVars.Damage,
                this.Owner.Creature,
                this);
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
    }
}