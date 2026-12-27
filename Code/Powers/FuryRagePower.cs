using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Monsters.Bosses;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Alecto's Rage mechanic. Every time Alecto loses HP (from any hit), gains +1 Rage.
/// Reaching 10 Rage immediately primes Blood Frenzy (5x5 / A9+: 6x5) for her next turn.
/// </summary>
public sealed class FuryRagePower : UnderworldPower
{
    public const int Threshold = 10;

    private sealed class Data
    {
        public int Rage;
    }

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Threshold", Threshold)
    ];

    public override int DisplayAmount => GetInternalData<Data>().Rage;

    public bool IsFull => GetInternalData<Data>().Rage >= Threshold;

    public void AddRage(int amount, bool allowImmediateMoveSwitch = true)
    {
        if (amount <= 0 || !base.Owner.IsAlive)
        {
            return;
        }

        Data data = GetInternalData<Data>();
        data.Rage = Math.Min(Threshold, data.Rage + amount);
        InvokeDisplayAmountChanged();
        Flash();

        if (data.Rage >= Threshold && allowImmediateMoveSwitch && base.Owner.Monster is Alecto alecto)
        {
            alecto.TryQueueBloodFrenzyImmediately();
        }
    }

    public void ResetRage()
    {
        Data data = GetInternalData<Data>();
        data.Rage = 0;
        InvokeDisplayAmountChanged();
    }

    public override Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target == base.Owner && result.UnblockedDamage > 0 && base.Owner.IsAlive)
        {
            AddRage(1, allowImmediateMoveSwitch: true);
        }

        return Task.CompletedTask;
    }
}
