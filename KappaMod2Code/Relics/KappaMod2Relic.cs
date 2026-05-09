using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using KappaMod2.KappaMod2Code.Character;
using KappaMod2.KappaMod2Code.Extensions;
using Godot;

namespace KappaMod2.KappaMod2Code.Relics;

[Pool(typeof(KappaMod2RelicPool))]
public abstract class KappaMod2Relic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}