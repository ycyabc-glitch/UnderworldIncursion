using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Monsters.Bosses;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Lernie's phase gate. Damage cannot push her past 66% or 33% HP;
/// reaching either threshold immediately raises <see cref="HydraShellPower"/> and queues her summon move.
/// </summary>
public sealed class HydraRegrowthPower : UnderworldPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<HydraShellPower>()
    ];

    public override decimal ModifyHpLostAfterOsty(
        Creature target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (!CombatManager.Instance.IsInProgress || target != base.Owner || target.Monster is not BoneHydra hydra)
        {
            return amount;
        }

        return hydra.ClampHpLossToThreshold(amount);
    }

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target == base.Owner && target.Monster is BoneHydra hydra && hydra.CanLockNextWave)
        {
            Flash();
            await hydra.TryLockNextWave();
        }
    }
}
