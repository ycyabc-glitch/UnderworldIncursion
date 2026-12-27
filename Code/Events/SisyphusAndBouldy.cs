using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Relics;

namespace UnderworldIncursion.Code.Events;

/// <summary>
/// Sisyphus &amp; Bouldy (Acts 1–2).
/// Choose between healing 30% Max HP, 80 Gold (Obols), upgrading 1 card ("Darkness"),
/// or greeting Bouldy for Bouldy's Friendship (+1 Block at start of combat).
/// </summary>
public sealed class SisyphusAndBouldy : CustomEventModel
{
    public const int GoldReward = 80;

    public override string? CustomInitialPortraitPath => "sisyphus_and_bouldy.png".EventBackgroundPath();

    public override ActModel[] Acts => ModelDb.Acts.Where(a => a.Index <= 1).ToArray();

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new HealVar(1m),
        new GoldVar(GoldReward)
    ];

    public override void CalculateVars()
    {
        base.CalculateVars();
        if (base.Owner != null)
        {
            decimal healAmount = Math.Max(1m, Math.Round(base.Owner.Creature.MaxHp * 0.30m));
            base.DynamicVars.Heal.BaseValue = healAmount;
        }
    }

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        List<EventOption> options =
        [
            new EventOption(this, AcceptHealing, $"{Id.Entry}.pages.INITIAL.options.HEAL"),
            new EventOption(this, AcceptGold, $"{Id.Entry}.pages.INITIAL.options.GOLD")
        ];

        bool hasUpgradable = base.Owner.Deck.Cards.Any(c => c.IsUpgradable);
        if (hasUpgradable)
        {
            options.Add(new EventOption(this, AcceptDarkness, $"{Id.Entry}.pages.INITIAL.options.DARKNESS"));
        }
        else
        {
            options.Add(new EventOption(this, null, $"{Id.Entry}.pages.INITIAL.options.DARKNESS_LOCKED"));
        }

        if (base.Owner.Relics.All(r => r is not BouldysFriendship))
        {
            options.Add(new EventOption(
                this,
                GreetBouldy,
                $"{Id.Entry}.pages.INITIAL.options.BOULDY",
                HoverTipFactory.FromRelic<BouldysFriendship>()));
        }

        return options;
    }

    private async Task AcceptHealing()
    {
        await CreatureCmd.Heal(base.Owner.Creature, base.DynamicVars.Heal.BaseValue);
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.HEAL.description"));
    }

    private async Task AcceptGold()
    {
        await PlayerCmd.GainGold(base.DynamicVars.Gold.BaseValue, base.Owner);
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.GOLD.description"));
    }

    private async Task AcceptDarkness()
    {
        CardSelectorPrefs prefs = new(CardSelectorPrefs.UpgradeSelectionPrompt, 1);
        List<CardModel> selected = (await CardSelectCmd.FromDeckForUpgrade(base.Owner, prefs)).ToList();
        foreach (CardModel card in selected)
        {
            CardCmd.Upgrade(card, CardPreviewStyle.EventLayout);
        }

        SetEventFinished(L10NLookup($"{Id.Entry}.pages.DARKNESS.description"));
    }

    private async Task GreetBouldy()
    {
        await RelicCmd.Obtain<BouldysFriendship>(base.Owner);
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.BOULDY.description"));
    }
}
