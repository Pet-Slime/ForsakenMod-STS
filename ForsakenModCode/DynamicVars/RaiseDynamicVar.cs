using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using ForsakenMod.ForsakenModCode.Helpers;

namespace ForsakenMod.ForsakenModCode.DynamicVars;

public sealed class RaiseDynamicVar : DynamicVar
{
    public RaiseDynamicVar(decimal baseValue)
        : base("Raise", baseValue)
    {
    }

    protected override decimal GetBaseValueForIConvertible()
    {
        if (_owner is not CardModel card)
            return base.GetBaseValueForIConvertible();

        var creature = card.Owner?.Creature;

        decimal baseValue = this.BaseValue;

        if (creature == null)
            return baseValue;

        return RaiseModifierHelper.ModifyRaise(
            creature,
            (int)baseValue
        );
    }

    public override void UpdateCardPreview(
        CardModel card,
        CardPreviewMode previewMode,
        Creature? target,
        bool runGlobalHooks)
    {
        if (card == null)
            return;

        var creature = card.Owner?.Creature;

        int baseValue = (int)this.BaseValue;

        int modified = creature == null
            ? baseValue
            : RaiseModifierHelper.ModifyRaise(creature, baseValue);

        this.BaseValue = baseValue;
        this.EnchantedValue = modified;
        this.PreviewValue = modified;
    }
}