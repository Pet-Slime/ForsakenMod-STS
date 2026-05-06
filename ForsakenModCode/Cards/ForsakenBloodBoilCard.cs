using System.Collections.Generic;
using System.Threading.Tasks;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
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

    // ------------------
    // VARIABLES
    // ------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new DamageVar(BaseDamage, ValueProp.Move);
        }
    }

    // ------------------
    // PLAY
    // ------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        // ------------------
        // INITIAL HIT
        // ------------------
        await HitAllEnemies(ctx);

        // ------------------
        // DRAW
        // ------------------
        await CardPileCmd.Draw(ctx, 1, this.Owner);
        
        await Cmd.CustomScaledWait(0.15f, 0.25f);

        // ------------------
        // LOOP
        // ------------------
        VirulentTrackerHelper.Reset();

        await CardPileCmd.Draw(ctx, 1, this.Owner);

        await Cmd.CustomScaledWait(0.15f, 0.25f);

        int repeats = VirulentTrackerHelper.GetTriggers();

        for (int i = 0; i < repeats; i++)
        {
            await HitAllEnemies(ctx);
            await Cmd.CustomScaledWait(0.1f, 0.2f);
        }
        
        VirulentTrackerHelper.Reset();
    }
    // ------------------
    // DAMAGE HELPER
    // ------------------
    private async Task HitAllEnemies(PlayerChoiceContext ctx)
    {
        foreach (var enemy in this.CombatState?.HittableEnemies)
        {
            await CreatureCmd.Damage(
                ctx,
                enemy,
                this.DynamicVars.Damage,
                this.Owner.Creature,
                this);
        }
    }

    // ------------------
    // UPGRADE
    // ------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Damage.UpgradeValueBy(UpgradeDamage);
    }
}