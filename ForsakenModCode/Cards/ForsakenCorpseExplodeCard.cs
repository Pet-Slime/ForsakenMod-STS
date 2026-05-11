using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using ForsakenMod.ForsakenModCode.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenCorpseExplodeCard : ForsakenModCard
{
    public ForsakenCorpseExplodeCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Uncommon,
            TargetType.AllEnemies)
    {
    }


    // -------------------------------------------------
    // RAISE
    // -------------------------------------------------
    protected override IEnumerable<DynamicVar> CanonicalVars
    {
        get
        {
            yield return new RaiseDynamicVar(4);
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var player = this.Owner!;
        var creature = player.Creature;

        var queue = GhoulComponent.GetOrCreate(creature);

        int raise = (int)this.DynamicVars["Raise"].BaseValue;

        // -------------------------------
        // SEED GHOUL (IMPORTANT ORDER)
        // -------------------------------
        await queue.Channel(new GhoulModel(raise), ctx);

        // -------------------------------
        // CONSUME ALL GHOULS
        // -------------------------------
        int total = await queue.ConsumeAllGhouls(ctx);

        if (total <= 0)
            return;

        // -------------------------------
        // DEAL AoE DAMAGE
        // -------------------------------
        var combat = creature.CombatState;

        var enemies = combat
            .GetOpponentsOf(creature)
            .Where(e => e.IsHittable)
            .ToList();

        foreach (var enemy in enemies)
        {
            await CreatureCmd.Damage(
                ctx,
                enemy,
                total,
                ValueProp.Unpowered,
                creature);
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars["Raise"].UpgradeValueBy(3); // 5 → 8
    }
}