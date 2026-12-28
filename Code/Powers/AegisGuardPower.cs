using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Theseus's Aegis Guard passive: if Theseus takes less than 25 unblocked damage during the player's turn,
/// he gains 15 Block at the end of the player's turn.
/// </summary>
public sealed class AegisGuardPower : UnderworldPower
{
    public const int DamageThreshold = 25;
    public const int GuardBlock = 15;

    private sealed class Data
    {
        public int DamageTakenThisTurn;
    }

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Threshold", DamageThreshold),
        new BlockVar(GuardBlock, ValueProp.Unpowered)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side == CombatSide.Player)
        {
            GetInternalData<Data>().DamageTakenThisTurn = 0;
        }

        return Task.CompletedTask;
    }

    public override Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target == base.Owner && result.UnblockedDamage > 0)
        {
            GetInternalData<Data>().DamageTakenThisTurn += result.UnblockedDamage;
        }

        return Task.CompletedTask;
    }

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !base.Owner.IsAlive)
        {
            return;
        }

        if (GetInternalData<Data>().DamageTakenThisTurn < DamageThreshold)
        {
            Flash();
            await CreatureCmd.GainBlock(base.Owner, base.DynamicVars.Block, null);
        }
    }
}
