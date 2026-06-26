using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.DynamicVars;

public sealed class
    CorruptedDynamicVar
    : DynamicVar
{
    public const string
        Key =
            "Corrupted";

    public
        CorruptedDynamicVar()
        : base(
            Key,
            0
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
            CorruptedHelper
                .GetAmount(
                    card
                );

        this.BaseValue =
            this.PreviewValue;
    }

    // -------------------------------------------------
    // VALUE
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
            CorruptedHelper
                .GetAmount(
                    card
                );
    }

    // -------------------------------------------------
    // STRING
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
            CorruptedHelper
                .GetAmount(
                    card
                )
                .ToString();
    }
}