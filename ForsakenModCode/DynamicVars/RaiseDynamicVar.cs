using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace ForsakenMod.ForsakenModCode.DynamicVars;

/// <summary>
/// Simple DynamicVar for Ghoul stacks (Raise).
/// </summary>
public sealed class RaiseDynamicVar : DynamicVar
{
    public RaiseDynamicVar(decimal baseValue)
        : base("Raise", baseValue)
    {
    }

    public int IntValue => (int)BaseValue;
}