using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace ForsakenMod.ForsakenModCode.Interfaces;

public interface IGoldGlowProvider
{
    bool ShouldApplyGoldGlow(CardModel card);
}