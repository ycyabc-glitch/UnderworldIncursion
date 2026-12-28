using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Monsters.Bosses;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Lernie's Impervious Shell. While any Hydra Head is alive, Lernie takes 0 damage from all sources.
/// Defeating the final Hydra Head immediately shatters the shell, Stuns Lernie for 1 turn,
/// and grants Lernie +2 permanent Strength.
/// </summary>
public sealed class HydraShellPower : UnderworldPower
{
    private sealed class Data
    {
        public bool Broken;
    }

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        StunIntent.GetStaticHoverTip()
    ];

    public override decimal ModifyDamageCap(
        Creature? target,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target == base.Owner)
        {
            return 0m;
        }

        return decimal.MaxValue;
    }

    public override decimal ModifyHpLostAfterOsty(
        Creature target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (!CombatManager.Instance.IsInProgress || target != base.Owner)
        {
            return amount;
        }

        return 0m;
    }

    public override Task AfterModifyingHpLostAfterOsty()
    {
        Flash();
        return Task.CompletedTask;
    }

    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext,
        Creature creature,
        CardModel? source,
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (creature.Monster is not HydraHeadBase || !base.Owner.IsAlive)
        {
            return;
        }

        Data data = GetInternalData<Data>();
        if (data.Broken)
        {
            return;
        }

        bool anyHeadAlive = base.CombatState.Enemies.Any(e =>
            e.IsAlive && e != creature && e.Monster is HydraHeadBase);

        if (anyHeadAlive)
        {
            return;
        }

        data.Broken = true;
        Creature owner = base.Owner;
        string? nextMoveId = owner.Monster is BoneHydra ? BoneHydra.AfterShellStateId : null;
        Flash();
        await PowerCmd.Remove(this);
        await CreatureCmd.Stun(owner, nextMoveId);
        await PowerCmd.Apply<StrengthPower>(choiceContext, owner, 2m, owner, null);
    }
}
