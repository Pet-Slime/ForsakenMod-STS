using System.Linq;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.DynamicVars;

public sealed class
    InevitabilityBlockVar
    : DynamicVar
{
    public const string
        Key =
            "InevitabilityBlock";

    public
        InevitabilityBlockVar(
            decimal blockPerCard)
        : base(
            Key,
            blockPerCard
        )
    {
    }

    // -------------------------------------------------
    // PREVIEW
    // -------------------------------------------------
    public override void
        UpdateCardPreview(
            CardModel card,
            CardPreviewMode previewMode,
            Creature? target,
            bool runGlobalHooks)
    {
        this.PreviewValue =
            GetCurrentValue(
                card
            );
    }

    // -------------------------------------------------
    // LIVE VALUE
    // -------------------------------------------------
    protected override decimal
        GetBaseValueForIConvertible()
    {
        if (
            this._owner
            is not
            CardModel card
        )
        {
            return BaseValue;
        }

        return
            GetCurrentValue(
                card
            );
    }

    // -------------------------------------------------
    // DISPLAY
    // -------------------------------------------------
    public override string
        ToString()
    {
        if (
            this._owner
            is not
            CardModel card
        )
        {
            return BaseValue
                .ToString();
        }

        return
            GetCurrentValue(
                card
            )
            .ToString();
    }

    // -------------------------------------------------
    // HELPER
    // -------------------------------------------------
    private decimal
        GetCurrentValue(
            CardModel card)
    {
        int createdCards =
            CombatManager
                .Instance
                .History
                .Entries
                .OfType<
                    CardGeneratedEntry>()
                .Count(
                    c =>
                        c.Creator
                        ==
                        card.Owner
                );

        return
            createdCards
            *
            BaseValue;
    }
}