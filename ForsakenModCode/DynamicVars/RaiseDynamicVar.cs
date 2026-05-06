using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Cards;

using ForsakenMod.ForsakenModCode.Helpers;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.DynamicVars;

public sealed class RaiseDynamicVar : DynamicVar
{
    public const string Key = "Raise";

    public RaiseDynamicVar(decimal amount)
        : base(Key, amount)
    {
    }

    public decimal GetValue(CardModel card)
    {
        var creature = card.Owner?.Creature;

        if (creature == null)
            return BaseValue;

        int baseValue = (int)BaseValue;
        int modified = RaiseHelper.GetModifiedRaise(creature, baseValue);

        return modified;
    }

    public bool IsModified(CardModel card)
    {
        return GetValue(card) != BaseValue;
    }
}