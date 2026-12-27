using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace UnderworldIncursion.Code.Relics;

/// <summary>
/// Chaos Boon (Greed):
/// Curse (3 combats): Merchant prices are increased by 25%.
/// Reward: Gain 150 Gold.
/// </summary>
public sealed class ChaosPactGreed : ChaosPactBaseRelic
{
    public const int GoldReward = 150;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Combats", DefaultCurseCombats),
        new GoldVar(GoldReward)
    ];

    public override decimal ModifyMerchantPrice(Player player, MerchantEntry entry, decimal cost)
    {
        if (!IsCurseActive || player != base.Owner || !LocalContext.IsMe(base.Owner))
        {
            return cost;
        }

        return Math.Ceiling(cost * 1.25m);
    }

    protected override async Task GrantChaosReward()
    {
        await PlayerCmd.GainGold(base.DynamicVars.Gold.BaseValue, base.Owner);
    }
}
