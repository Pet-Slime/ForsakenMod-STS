using System.Collections.Generic;
using ForsakenMod.ForsakenModCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Helpers;


public static class PlagueRegistry
{
    /// <summary>
    /// Returns all Plague card models using ModelDb (canonical instances).
    /// </summary>
    public static IEnumerable<CardModel> GetAllPlagues()
    {
        yield return ModelDb.Card<ForsakenEbonPlagueCard>();
        yield return ModelDb.Card<ForsakenBloodPlagueCard>();
        yield return ModelDb.Card<ForsakenNecroPlagueCard>();
        yield return ModelDb.Card<ForsakenUndeathPlagueCard>();
    }
}