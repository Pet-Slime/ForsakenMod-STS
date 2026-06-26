using BaseLib.Abstracts;
using ForsakenMod.ForsakenModCode.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace ForsakenMod.ForsakenModCode.Powers;

public class ForsakenTempStrengthLossPower :
    TemporaryStrengthPower,
    ICustomModel
{
    protected override bool IsPositive => false;

    public override AbstractModel OriginModel =>
        ModelDb.Card<ForsakenDeathGripCard>();
}