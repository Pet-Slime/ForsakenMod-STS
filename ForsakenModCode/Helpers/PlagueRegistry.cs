using System.Collections.Generic;
using ForsakenMod.ForsakenModCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Helpers;


public static class PlagueRegistry
{
    public static IEnumerable<CardModel> GetAllPlagues()
    {
        yield return ModelDb.Card<ForsakenEbonPlagueCard>();
        yield return ModelDb.Card<ForsakenBloodPlagueCard>();
        yield return ModelDb.Card<ForsakenNecroticPlagueCard>();
        yield return ModelDb.Card<ForsakenUndeathPlagueCard>();
    }
}