using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Relics;

namespace UnderworldIncursion.Code.Events;

/// <summary>
/// Chaos Gate (Any Act).
/// Step into the void for 6 HP to pick 1 of 2 random Chaos Pacts (3-combat curse -> strong permanent reward),
/// or walk away unharmed.
/// </summary>
public sealed class ChaosGate : CustomEventModel
{
    public const int EntryHpCost = 6;

    private static readonly Func<RelicModel>[] AllChaosPacts =
    [
        () => ModelDb.Relic<ChaosPactFog>(),
        () => ModelDb.Relic<ChaosPactFury>(),
        () => ModelDb.Relic<ChaosPactBlood>(),
        () => ModelDb.Relic<ChaosPactGreed>(),
        () => ModelDb.Relic<ChaosPactHaze>()
    ];

    public override string? CustomInitialPortraitPath => "chaos_gate.png".EventBackgroundPath();

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("HpLoss", EntryHpCost)
    ];

    protected override IReadOnlyList<EventOption> GenerateInitialOptions()
    {
        return
        [
            new EventOption(this, EnterRift, $"{Id.Entry}.pages.INITIAL.options.ENTER_RIFT"),
            new EventOption(this, Leave, $"{Id.Entry}.pages.INITIAL.options.LEAVE")
        ];
    }

    private async Task EnterRift()
    {
        await CreatureCmd.Damage(
            new ThrowingPlayerChoiceContext(),
            base.Owner.Creature,
            base.DynamicVars["HpLoss"].BaseValue,
            ValueProp.Unblockable | ValueProp.Unpowered,
            null,
            null);

        List<RelicModel> candidates = AllChaosPacts
            .Select(factory => factory())
            .Where(relic => base.Owner.Relics.All(owned => owned.Id != relic.Id))
            .ToList();

        if (candidates.Count < 2)
        {
            candidates = AllChaosPacts.Select(factory => factory()).ToList();
        }

        List<RelicModel> offered = [];
        int offerCount = Math.Min(2, candidates.Count);
        for (int i = 0; i < offerCount; i++)
        {
            int idx = base.Rng.NextInt(candidates.Count);
            offered.Add(candidates[idx]);
            candidates.RemoveAt(idx);
        }

        List<EventOption> boonOptions = [];
        foreach (RelicModel pact in offered)
        {
            RelicModel capturedPact = pact;
            string optionKey = GetBoonOptionKey(capturedPact);
            boonOptions.Add(new EventOption(
                this,
                () => AcceptBoon(capturedPact),
                $"{Id.Entry}.pages.CHOOSE_BOON.options.{optionKey}",
                HoverTipFactory.FromRelic(capturedPact)));
        }

        SetEventState(L10NLookup($"{Id.Entry}.pages.CHOOSE_BOON.description"), boonOptions);
    }

    private async Task AcceptBoon(RelicModel canonicalPact)
    {
        await RelicCmd.Obtain(canonicalPact.ToMutable(), base.Owner);
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.BOON_ACCEPTED.description"));
    }

    private Task Leave()
    {
        SetEventFinished(L10NLookup($"{Id.Entry}.pages.LEAVE.description"));
        return Task.CompletedTask;
    }

    private static string GetBoonOptionKey(RelicModel pact)
    {
        return pact switch
        {
            ChaosPactFog => "FOG",
            ChaosPactFury => "FURY",
            ChaosPactBlood => "BLOOD",
            ChaosPactGreed => "GREED",
            _ => "HAZE"
        };
    }
}
