using BaseLib.Abstracts;
using BaseLib.Extensions;
using KappaMod2.KappaMod2Code.Extensions;
using Godot;

namespace KappaMod2.KappaMod2Code.Powers;

public abstract class KappaMod2Power : CustomPowerModel
{
    //Loads from KappaMod2/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}