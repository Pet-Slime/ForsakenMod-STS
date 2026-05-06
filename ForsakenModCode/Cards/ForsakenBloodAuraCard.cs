using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenBloodAuraCard : ForsakenModCard
{
    public ForsakenBloodAuraCard()
        : base(
            1,
            CardType.Power,
            CardRarity.Uncommon,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // TAGS
    // -------------------------------------------------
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
            yield return new HealVar(2);
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner.Creature;

        // ------------------
        // HP LOSS (Breakthrough style)
        // ------------------
        await CreatureCmd.Damage(
            ctx,
            creature,
            5,
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move,
            this
        );

        // ------------------
        // APPLY POWER
        // ------------------
        await PowerCmd.Apply<ForsakenBloodAuraPower>(
            creature,
            this.DynamicVars.Heal.BaseValue,
            creature,
            this
        );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars.Heal.UpgradeValueBy(3);
    }
}