using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Runs;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Relics;

namespace UnderworldIncursion.Code.Events;

/// <summary>
/// Patroclus (Act 3 / Glory).
/// Choose between Kiss of Styx (one-time Death Defiance healing 30% Max HP),
/// Ambrosia (heal to full HP), or Spear of Achilles (choose 1 upgraded Rare Attack + +2 Strength next combat).
/// </summary>
public sealed class Patroclus : CustomEventModel
{
    public override string? CustomInitialPortraitPath => "patroclus.png".EventBackgroundPath();

    public override ActModel[] Acts => ModelDb.Acts.Where(a => a.Index == 2).ToArray();

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        return
        [
            new EventOption(
                this,
                TakeKissOfStyx,
                $"{Id.Entry}.pages.INITIAL.options.KISS_OF_STYX",
                HoverTipFactory.FromRelic<KissOfStyx>()),
            new EventOption(this, DrinkAmbrosia, $"{Id.Entry}.pages.INITIAL.options.AMBROSIA"),
            new EventOption(
                this,
                TakeSpearOfAchilles,
                $"{Id.Entry}.pages.INITIAL.options.SPEAR_OF_ACHILLES",
                HoverTipFactory.FromRelic<SpearOfAchilles>())
        ];
    }

    private async Task TakeKissOfStyx()
    {
        await RelicCmd.Obtain<KissOfStyx>(base.Owner);
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.KISS_OF_STYX.description"));
    }

    private async Task DrinkAmbrosia()
    {
        decimal missingHp = Math.Max(0m, base.Owner.Creature.MaxHp - base.Owner.Creature.CurrentHp);
        if (missingHp > 0m)
        {
            await CreatureCmd.Heal(base.Owner.Creature, missingHp);
        }

        SetEventFinished(L10NLookup($"{Id.Entry}.pages.AMBROSIA.description"));
    }

    private async Task TakeSpearOfAchilles()
    {
        CardCreationOptions options = CardCreationOptions.ForNonCombatWithUniformOdds(
            [base.Owner.Character.CardPool],
            c => c.Rarity == CardRarity.Rare && c.Type == CardType.Attack);

        List<CardModel> offered = CardFactory.CreateForReward(base.Owner, 3, options)
            .Select(r => r.Card)
            .ToList();

        foreach (CardModel card in offered)
        {
            if (card.IsUpgradable)
            {
                CardCmd.Upgrade(card, CardPreviewStyle.None);
            }
        }

        if (offered.Count > 0)
        {
            CardSelectorPrefs prefs = new(L10NLookup($"{Id.Entry}.pages.SPEAR_SELECT.prompt"), 1);
            CardModel? chosen = (await CardSelectCmd.FromSimpleGrid(
                new ThrowingPlayerChoiceContext(),
                offered,
                base.Owner,
                prefs)).FirstOrDefault();

            if (chosen != null)
            {
                CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(chosen, PileType.Deck), 2f);
            }
        }

        await RelicCmd.Obtain<SpearOfAchilles>(base.Owner);
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.SPEAR_OF_ACHILLES.description"));
    }
}
