using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using UnderworldIncursion.Code.Cards;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Bone Hydra (Magma Variant): Lernie's main attack moves shuffle 1 extra Magma into the discard pile.
/// </summary>
public sealed class HydraMagmaHeadPower : UnderworldPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Magma>()
    ];
}
