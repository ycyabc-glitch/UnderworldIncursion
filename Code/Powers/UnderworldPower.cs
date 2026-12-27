using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Entities.Powers;
using UnderworldIncursion.Code.Extensions;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Base class for all custom powers in Underworld Incursion.
/// Automatically resolves small and big icons from res://UnderworldIncursion/images/powers/.
/// </summary>
public abstract class UnderworldPower : CustomPowerModel
{
    public override string CustomPackedIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();

    public override string CustomBigIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();

    public abstract override PowerType Type { get; }

    public abstract override PowerStackType StackType { get; }
}
