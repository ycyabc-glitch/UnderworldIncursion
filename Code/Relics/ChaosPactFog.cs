using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace UnderworldIncursion.Code.Relics;

/// <summary>
/// Chaos Boon (Fog):
/// Curse (3 combats): Draw 1 fewer card on Turn 1.
/// Reward: Your next 4 card rewards contain +1 additional card choice.
/// </summary>
public sealed class ChaosPactFog : ChaosPactBaseRelic
{
    public const int RewardCardChoiceCount = 4;

    private int _extraCardChoicesRemaining;

    protected override bool KeepActiveAfterReward => true;

    protected override int PostRewardDisplayAmount => _extraCardChoicesRemaining;

    [SavedProperty]
    public int ExtraCardChoicesRemaining
    {
        get => _extraCardChoicesRemaining;
        set
        {
            AssertMutable();
            _extraCardChoicesRemaining = Math.Max(0, value);
            UpdateStatus();
            InvokeDisplayAmountChanged();
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Combats", DefaultCurseCombats),
        new DynamicVar("RewardCount", RewardCardChoiceCount)
    ];

    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        if (!IsCurseActive || player != base.Owner)
        {
            return count;
        }

        if (player.Creature.CombatState?.RoundNumber == 1)
        {
            Flash();
            return Math.Max(0m, count - 1m);
        }

        return count;
    }

    protected override Task GrantChaosReward()
    {
        ExtraCardChoicesRemaining = RewardCardChoiceCount;
        return Task.CompletedTask;
    }

    public override bool TryModifyCardRewardOptions(
        Player player,
        List<CardCreationResult> rewardOptions,
        CardCreationOptions creationOptions)
    {
        if (base.Owner != player || !RewardClaimed || ExtraCardChoicesRemaining <= 0)
        {
            return false;
        }

        if (!creationOptions.Flags.HasFlag(CardCreationFlags.IsCardReward))
        {
            return false;
        }

        bool allowDupes = false;
        List<CardModel> possible = creationOptions.GetPossibleCards(player).ToList();
        if (!possible.Any(c => IsDistinctOption(c, rewardOptions)))
        {
            allowDupes = true;
        }

        if (possible.Count == 0)
        {
            return false;
        }

        CardCreationOptions extraOptions = new CardCreationOptions(
            creationOptions.CardPools,
            CardCreationSource.Other,
            creationOptions.RarityOdds,
            c => (creationOptions.CardPoolFilter == null || creationOptions.CardPoolFilter(c))
                 && (allowDupes || IsDistinctOption(c, rewardOptions)))
            .WithFlags(CardCreationFlags.NoModifyHooks | CardCreationFlags.NoCardPoolModifications);

        CardModel? extraCard = CardFactory.CreateForReward(base.Owner, 1, extraOptions).FirstOrDefault()?.Card;
        if (extraCard == null)
        {
            return false;
        }

        CardCreationResult result = new(extraCard);
        result.ModifyCard(extraCard, this);
        rewardOptions.Add(result);

        ExtraCardChoicesRemaining--;
        return true;
    }

    public override Task AfterModifyingCardRewardOptions()
    {
        Flash();
        return Task.CompletedTask;
    }

    private static bool IsDistinctOption(CardModel card, List<CardCreationResult> rewardOptions)
    {
        return rewardOptions.TrueForAll(existing => existing.originalCard.Id != card.Id);
    }
}
