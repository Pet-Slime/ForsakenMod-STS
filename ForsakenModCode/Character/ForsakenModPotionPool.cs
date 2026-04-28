using BaseLib.Abstracts;
using ForsakenMod.ForsakenModCode.Extensions;
using Godot;

namespace ForsakenMod.ForsakenModCode.Character;

public class ForsakenModPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => ForsakenMod.ForsakenColor;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}