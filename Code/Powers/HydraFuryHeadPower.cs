using MegaCrit.Sts2.Core.Entities.Powers;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Bone Hydra (Fury Variant): Lernie begins combat with +2 Strength.
/// </summary>
public sealed class HydraFuryHeadPower : UnderworldPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;
}
