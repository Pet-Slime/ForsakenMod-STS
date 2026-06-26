using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.DynamicVars;

public sealed class
    CostBlockVar
    : DynamicVar
{
    public const string
        Key =
            "CostBlock";

    public
        CostBlockVar()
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
    // DISPLAY ONLY
    // -------------------------------------------------
    public override string
        ToString()
    {
        return
            PreviewValue
                .ToString();
    }

    // -------------------------------------------------
    // HELPER
    // -------------------------------------------------
    private static decimal
        GetCurrentValue(
            CardModel card)
    {
        return
            card
                .EnergyCost
                .GetWithModifiers(
                    CostModifiers.All
                )
            * 2;
    }
}