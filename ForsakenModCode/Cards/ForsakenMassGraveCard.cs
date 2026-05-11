using System.Collections.Generic;
using System.Threading.Tasks;

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

using ForsakenMod.ForsakenModCode.Character;
using ForsakenMod.ForsakenModCode.DynamicVars;
using ForsakenMod.ForsakenModCode.Ghouls;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.Cards;


public sealed class ForsakenMassGraveCard
    : ForsakenModCard
{
    private int _slotGain = 1;
    private int _empowerCount = 2;

    public ForsakenMassGraveCard()
        : base(
            1,
            CardType.Skill,
            CardRarity.Common,
            TargetType.Self)
    {
    }

    // -------------------------------------------------
    // KEYWORDS
    // -------------------------------------------------
    public override IEnumerable<CardKeyword>
        CanonicalKeywords
    {
        get
        {
            yield return ForsakenKeywords.Empower;
            yield return CardKeyword.Exhaust;
        }
    }

    // -------------------------------------------------
    // TAGS
    // -------------------------------------------------
    protected override HashSet<CardTag>
        CanonicalTags
    {
        get
        {
            return new()
            {
                ForsakenTags.Blood
            };
        }
    }

    // -------------------------------------------------
    // VARIABLES
    // -------------------------------------------------
    protected override IEnumerable<
        MegaCrit.Sts2.Core.Localization.DynamicVars.DynamicVar>
        CanonicalVars
    {
        get
        {
            yield return
                new RaiseDynamicVar(0);
        }
    }

    // -------------------------------------------------
    // PLAY
    // -------------------------------------------------
    protected override async Task OnPlay(
        PlayerChoiceContext ctx,
        CardPlay play)
    {
        var creature =
            this.Owner?.Creature;

        if (creature == null)
            return;

        var queue =
            GhoulComponent
                .GetOrCreate(
                    creature
                );

        // ------------------
        // ADD SLOT(S)
        // ------------------
        queue.AddBaseCapacity(
            _slotGain
        );

        // ------------------
        // EMPOWER
        // ------------------
        int raiseAmount =
            await DiscardValueHelper
                .DiscardAndSum(
                    ctx,
                    this.Owner,
                    _empowerCount,
                    this
                );

        if (raiseAmount <= 0)
            return;

        // ------------------
        // APPLY RAISE MODS
        // ------------------
        raiseAmount =
            RaiseHelper
                .GetModifiedRaise(
                    creature,
                    raiseAmount
                );

        // ------------------
        // SUMMON INTO
        // OPEN SLOTS
        // ------------------
        int openSlots =
            queue.Capacity
            - queue.Ghouls.Count;

        if (openSlots <= 0)
            return;

        for (
            int i = 0;
            i < openSlots;
            i++
        )
        {
            await queue.Channel(
                new GhoulModel(
                    raiseAmount
                ),
                ctx
            );
        }
    }

    // -------------------------------------------------
    // UPGRADE
    // -------------------------------------------------
    protected override void OnUpgrade()
    {
        _slotGain = 2;
    }
}