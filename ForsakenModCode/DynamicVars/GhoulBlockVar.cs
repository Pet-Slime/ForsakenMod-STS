using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Ghouls;

namespace ForsakenMod.ForsakenModCode.DynamicVars;

public sealed class
    GhoulBlockVar
    : DynamicVar
{
    public const string
        Key =
            "GhoulBlock";

    public
        GhoulBlockVar()
        : base(
            Key,
            0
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
            return 0;
        }

        return
            GetCurrentValue(
                card
            );
    }

    // -------------------------------------------------
    // STRING DISPLAY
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
            return "0";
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
        var creature =
            card.Owner
                ?.Creature;

        if (
            creature == null
        )
        {
            return 0;
        }

        var queue =
            GhoulComponent
                .Get(
                    creature
                );

        return
            queue?.TotalRaise
            ?? 0;
    }
}