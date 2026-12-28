using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;

namespace UnderworldIncursion.Code.Modifiers;

/// <summary>
/// Pact of Punishment — Convenience Fee (+1 Heat).
/// Increases all Merchant prices by 30%.
/// </summary>
public sealed class ConvenienceFeeModifier : UnderworldModifier
{
    public override int SortOrder => 14;

    public override decimal ModifyMerchantPrice(Player player, MerchantEntry entry, decimal cost)
    {
        return Math.Ceiling(cost * 1.30m);
    }
}
