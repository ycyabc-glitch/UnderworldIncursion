using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using UnderworldIncursion.Code.Cards;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Relics;

namespace UnderworldIncursion.Code.Events;

/// <summary>
/// Eurydice's Kitchen (Act 2 / Hive).
/// Choose between Ambrosia Delight (+10 Max HP &amp; Heal 10), Refreshing Nectar (Golden Leaf Aroma relic),
/// or Pom Porridge (Upgrade 3 random cards, gain Longing curse).
/// </summary>
public sealed class EurydicesKitchen : CustomEventModel
{
    public const int MaxHpGain = 10;
    public const int PomUpgradeCount = 3;

    public override string? CustomInitialPortraitPath => "eurydices_kitchen.png".EventBackgroundPath();

    public override ActModel[] Acts => ModelDb.Acts.Where(a => a.Index == 1).ToArray();

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new MaxHpVar(MaxHpGain),
        new DynamicVar("Upgrades", PomUpgradeCount)
    ];

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        return
        [
            new EventOption(this, AmbrosiaDelight, $"{Id.Entry}.pages.INITIAL.options.AMBROSIA_DELIGHT"),
            new EventOption(
                this,
                RefreshingNectar,
                $"{Id.Entry}.pages.INITIAL.options.REFRESHING_NECTAR",
                HoverTipFactory.FromRelic<GoldenLeafAroma>()),
            new EventOption(
                this,
                PomPorridge,
                $"{Id.Entry}.pages.INITIAL.options.POM_PORRIDGE",
                HoverTipFactory.FromCard<Longing>())
        ];
    }

    private async Task AmbrosiaDelight()
    {
        // CreatureCmd.GainMaxHp increases Max HP and automatically heals by the same amount.
        await CreatureCmd.GainMaxHp(base.Owner.Creature, base.DynamicVars.MaxHp.BaseValue);
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.AMBROSIA_DELIGHT.description"));
    }

    private async Task RefreshingNectar()
    {
        await RelicCmd.Obtain<GoldenLeafAroma>(base.Owner);
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.REFRESHING_NECTAR.description"));
    }

    private async Task PomPorridge()
    {
        List<CardModel> upgradable = base.Owner.Deck.Cards
            .Where(c => c.IsUpgradable)
            .ToList();

        int count = Math.Min(PomUpgradeCount, upgradable.Count);
        List<CardModel> chosen = [];
        for (int i = 0; i < count; i++)
        {
            int idx = base.Rng.NextInt(upgradable.Count);
            chosen.Add(upgradable[idx]);
            upgradable.RemoveAt(idx);
        }

        if (chosen.Count > 0)
        {
            CardCmd.Upgrade(chosen, CardPreviewStyle.EventLayout);
        }

        CardModel curse = base.Owner.RunState.CreateCard<Longing>(base.Owner);
        CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(curse, PileType.Deck), 2f);

        SetEventFinished(L10NLookup($"{Id.Entry}.pages.POM_PORRIDGE.description"));
    }
}
