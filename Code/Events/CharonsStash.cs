using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Runs;
using UnderworldIncursion.Code.Encounters;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Relics;

namespace UnderworldIncursion.Code.Events;

/// <summary>
/// Charon's Stash (Shared / Any Act, combat event).
/// "Borrow" 150 Gold to immediately battle Charon (winning grants Charon's Loyalty Card: permanent 20% shop discount),
/// pay 75 Gold to remove 1 card, or leave politely.
/// </summary>
public sealed class CharonsStash : CustomEventModel
{
    public const int StolenGoldAmount = 150;
    public const int FerryGoldCost = 75;

    public override string? CustomInitialPortraitPath => "charons_stash.png".EventBackgroundPath();

    // Combat events must be shared so multiplayer lobbies transition together cleanly.
    public override bool IsShared => true;

    public override EncounterModel CanonicalEncounter => ModelDb.Encounter<CharonEventElite>();

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("StealGold", StolenGoldAmount),
        new DynamicVar("FerryCost", FerryGoldCost)
    ];

    public override bool IsAllowed(IRunState runState)
    {
        return runState.Players.All(p => p.Relics.All(r => r is not CharonsLoyaltyCard));
    }

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        List<EventOption> options =
        [
            new EventOption(
                this,
                BorrowStash,
                $"{Id.Entry}.pages.INITIAL.options.BORROW_STASH",
                HoverTipFactory.FromRelic<CharonsLoyaltyCard>())
        ];

        bool canPayFerry = base.Owner.Gold >= FerryGoldCost
                           && base.Owner.Deck.Cards.Any(c => c.IsRemovable);

        if (canPayFerry)
        {
            options.Add(new EventOption(this, PayFerry, $"{Id.Entry}.pages.INITIAL.options.PAY_FERRY"));
        }
        else
        {
            options.Add(new EventOption(this, null, $"{Id.Entry}.pages.INITIAL.options.PAY_FERRY_LOCKED"));
        }

        options.Add(new EventOption(this, Leave, $"{Id.Entry}.pages.INITIAL.options.LEAVE"));
        return options;
    }

    private async Task BorrowStash()
    {
        await PlayerCmd.GainGold(base.DynamicVars["StealGold"].BaseValue, base.Owner);

        List<Reward> extraRewards =
        [
            new RelicReward(ModelDb.Relic<CharonsLoyaltyCard>().ToMutable(), base.Owner)
        ];

        EnterCombatWithoutExitingEvent<CharonEventElite>(extraRewards, shouldResumeAfterCombat: false);
    }

    private async Task PayFerry()
    {
        await PlayerCmd.LoseGold(base.DynamicVars["FerryCost"].BaseValue, base.Owner, GoldLossType.Spent);

        CardSelectorPrefs prefs = new(CardSelectorPrefs.RemoveSelectionPrompt, 1);
        List<CardModel> selected = (await CardSelectCmd.FromDeckForRemoval(base.Owner, prefs)).ToList();
        if (selected.Count > 0)
        {
            await CardPileCmd.RemoveFromDeck(selected);
        }

        SetEventFinished(L10NLookup($"{Id.Entry}.pages.PAY_FERRY.description"));
    }

    private Task Leave()
    {
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.LEAVE.description"));
        return Task.CompletedTask;
    }
}
