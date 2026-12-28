using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Charon's passive tooltip power reflecting Strength gained from the player's Gold hoard.
/// </summary>
public sealed class FerrymansTollPower : UnderworldPower
{
    public const int GoldPerStrength = 100;
    public const int MaxBonusStrength = 5;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("GoldStep", GoldPerStrength),
        new DynamicVar("MaxBonus", MaxBonusStrength)
    ];
}
