using BaseLib.Abstracts;
using KappaMod2.KappaMod2Code.Extensions;
using Godot;

namespace KappaMod2.KappaMod2Code.Character;

public class KappaMod2PotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => KappaMod2.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}