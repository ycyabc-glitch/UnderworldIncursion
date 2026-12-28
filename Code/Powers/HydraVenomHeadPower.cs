using MegaCrit.Sts2.Core.Entities.Powers;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Bone Hydra (Venom Variant): Lernie's main attack moves apply 1 Weak to players.
/// </summary>
public sealed class HydraVenomHeadPower : UnderworldPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;
}
