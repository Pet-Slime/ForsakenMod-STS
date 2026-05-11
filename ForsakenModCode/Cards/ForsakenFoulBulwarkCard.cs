using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Extensions;
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;
using ForsakenMod.ForsakenModCode.Powers;

namespace ForsakenMod.ForsakenModCode.Cards;

public sealed class ForsakenFoulBulwarkCard
    : ForsakenModCard
{
    private const int BaseRaise = 8;
    private const int UpgradeRaise = 4;

    public ForsakenFoulBulwarkCard()
        : base(
            cost: 1,
            type: CardType.Skill,
            rarity: CardRarity.Rare,
            target: TargetType.Self)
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
            yield return new RaiseDynamicVar(
                BaseRaise
            );
        }
    }

    // -------------------------------------------------
    // HOVER
    // -------------------------------------------------
    protected override IEnumerable<IHoverTip>
        ExtraHoverTips
    {
        get
        {
            yield return HoverTipFactory
                .FromPower<ForsakenFoulBulwarkPower>();
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature = this.Owner?.Creature;
        if (creature == null)
            return;

        // ------------------
        // QUEUE
        // ------------------
        var queue =
            GhoulComponent.GetOrCreate(
                creature
            );

        // ------------------
        // RAISE VALUE
        // ------------------
        int baseRaise =
            this.DynamicVars
                .Raise()
                .IntValue;

        int raiseAmount =
            RaiseHelper.GetModifiedRaise(
                creature,
                baseRaise
            );

        // ------------------
        // CHANNEL GHOUL
        // ------------------
        await queue.Channel(
            new GhoulModel(
                raiseAmount
            ),
            ctx
        );

        // ------------------
        // APPLY POWER
        // ------------------
        await PowerCmd.Apply<
            ForsakenFoulBulwarkPower>(
            creature,
            1,
            creature,
            this
        );
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        this.DynamicVars
            .Raise()
            .UpgradeValueBy(
                UpgradeRaise
            );
    }
}