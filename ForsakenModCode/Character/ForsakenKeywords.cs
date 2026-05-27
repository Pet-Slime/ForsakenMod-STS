using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace ForsakenMod.ForsakenModCode.Character;





public static class ForsakenKeywords
{
    [CustomEnum(null)]
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Plagued;

    [CustomEnum(null)]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Virulent;
    
    [CustomEnum(null)]
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Empower;
    
    [CustomEnum(null)]
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Raise;
    
    [CustomEnum(null)]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Corrupted;
    
    
    
    [CustomEnum] public static CardTag Blood;
}