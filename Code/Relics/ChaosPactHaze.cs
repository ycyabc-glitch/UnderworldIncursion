using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace UnderworldIncursion.Code.Relics;

/// <summary>
/// Chaos Boon (Haze):
/// Curse (3 combats): At the start of combat, shuffle 1 Dazed into your draw pile.
/// Reward: Upgrade 3 random cards in your deck.
/// </summary>
public sealed class ChaosPactHaze : ChaosPactBaseRelic
{
    public const int UpgradeCount = 3;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Combats", DefaultCurseCombats),
        new DynamicVar("Upgrades", UpgradeCount)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<Dazed>()
    ];

    public override async Task BeforeCombatStart()
    {
        if (!IsCurseActive)
        {
            return;
        }

        Flash();
        await CardPileCmd.AddToCombatAndPreview<Dazed>(
            base.Owner.Creature,
            PileType.Draw,
            1,
            null,
            CardPilePosition.Random);
    }

    protected override Task GrantChaosReward()
    {
        List<CardModel> upgradable = base.Owner.Deck.Cards
            .Where(c => c.IsUpgradable)
            .ToList();

        int count = Math.Min(UpgradeCount, upgradable.Count);
        List<CardModel> chosen = [];
        for (int i = 0; i < count; i++)
        {
            int index = base.Owner.PlayerRng.Rewards.NextInt(upgradable.Count);
            chosen.Add(upgradable[index]);
            upgradable.RemoveAt(index);
        }

        if (chosen.Count > 0)
        {
            CardCmd.Upgrade(chosen, CardPreviewStyle.HorizontalLayout);
        }

        return Task.CompletedTask;
    }
}
