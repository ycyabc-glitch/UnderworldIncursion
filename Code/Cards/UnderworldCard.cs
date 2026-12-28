using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using UnderworldIncursion.Code.Extensions;

namespace UnderworldIncursion.Code.Cards;

/// <summary>
/// Base class for custom Status and Curse cards in Underworld Incursion.
/// </summary>
public abstract class UnderworldCard(int cost, CardType type, CardRarity rarity, TargetType target)
    : CustomCardModel(cost, type, rarity, target)
{
    protected override string PortraitPngPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigCardImagePath();

    public override string PortraitPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();

    public override string BetaPortraitPath => PortraitPath;
}
