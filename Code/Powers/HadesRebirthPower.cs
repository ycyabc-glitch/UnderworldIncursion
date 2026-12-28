using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using UnderworldIncursion.Code.Monsters.Bosses;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Lord Hades's multi-phase Death Defiance rebirth power (modeled on vanilla AdaptablePower).
/// Stack count shows remaining revives (1 normally; 2 under Extreme Measures 4).
/// Prevents combat from ending while Hades transitions into his next full HP bar.
/// </summary>
public sealed class HadesRebirthPower : UnderworldPower
{
    private sealed class Data
    {
        public bool IsReviving;
    }

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    private bool IsReviving => GetInternalData<Data>().IsReviving;

    public void CompleteRevive()
    {
        GetInternalData<Data>().IsReviving = false;
    }

    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext,
        Creature creature,
        CardModel? source,
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (wasRemovalPrevented || creature != base.Owner || creature.Monster is not LordHades hades)
        {
            return;
        }

        if (IsReviving)
        {
            return;
        }

        GetInternalData<Data>().IsReviving = true;
        Flash();
        await hades.TriggerRebirthState();
    }

    public override bool ShouldAllowHitting(Creature creature)
    {
        if (creature != base.Owner)
        {
            return true;
        }

        return !IsReviving;
    }

    public override bool ShouldStopCombatFromEnding()
    {
        return true;
    }

    public override bool ShouldCreatureBeRemovedFromCombatAfterDeath(Creature creature)
    {
        return creature != base.Owner;
    }

    public override bool ShouldPowerBeRemovedAfterOwnerDeath()
    {
        return false;
    }
}
