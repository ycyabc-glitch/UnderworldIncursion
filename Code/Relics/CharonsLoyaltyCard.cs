using System.Collections.Generic;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace UnderworldIncursion.Code.Relics;

/// <summary>
/// Reward for defeating Charon in his secret event fight.
/// Permanently discounts all Merchant prices by 20% (faithful to Hades' Loyalty Card).
/// </summary>
public sealed class CharonsLoyaltyCard : UnderworldRelic
{
    public const int DiscountPercent = 20;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Discount", DiscountPercent)
    ];

    public override decimal ModifyMerchantPrice(Player player, MerchantEntry entry, decimal cost)
    {
        if (player != base.Owner || !LocalContext.IsMe(base.Owner))
        {
            return cost;
        }

        return Math.Floor(cost * ((100m - base.DynamicVars["Discount"].BaseValue) / 100m));
    }
}
