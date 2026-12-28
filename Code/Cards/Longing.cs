using System.Collections.Generic;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace UnderworldIncursion.Code.Cards;

/// <summary>
/// Curse card granted by Eurydice's Pom Porridge option.
/// Unplayable and Retains in hand, permanently taking up a hand slot during combat.
/// </summary>
[Pool(typeof(CurseCardPool))]
public sealed class Longing : UnderworldCard
{
    public override int MaxUpgradeLevel => 0;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Unplayable,
        CardKeyword.Retain
    ];

    public Longing()
        : base(-1, CardType.Curse, CardRarity.Curse, TargetType.None)
    {
    }
}
