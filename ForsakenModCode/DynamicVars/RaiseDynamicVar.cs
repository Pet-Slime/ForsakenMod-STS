using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Entities.Creatures;

namespace ForsakenMod.ForsakenModCode.DynamicVars;

public sealed class
    RaiseDynamicVar
    : DynamicVar
{
    public const string
        Key =
            "Raise";

    public
        RaiseDynamicVar(
            decimal amount)
        : base(
            Key,
            amount
        )
    {
    }

    // -------------------------------------------------
    // PREVIEW UPDATE
    // -------------------------------------------------
    public override void
        UpdateCardPreview(
            CardModel card,
            CardPreviewMode previewMode,
            Creature? target,
            bool runGlobalHooks)
    {
        this.PreviewValue =
            GetModifiedValue(
                card
            );

        this.BaseValue =
            this.PreviewValue;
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
            GetModifiedValue(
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
            return
                BaseValue
                    .ToString();
        }

        return
            GetModifiedValue(
                    card
                )
                .ToString();
    }

    // -------------------------------------------------
    // HELPERS
    // -------------------------------------------------
    private decimal
        GetModifiedValue(
            CardModel card)
    {
        var creature =
            card
                .Owner
                ?.Creature;

        if (
            creature == null
        )
        {
            return BaseValue;
        }

        return
            RaiseHelper
                .GetModifiedRaise(
                    creature,
                    (int)
                    BaseValue
                );
    }
}