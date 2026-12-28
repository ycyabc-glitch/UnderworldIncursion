using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Greatshield Exalted passive: halves the damage of the first powered attack received each player turn.
/// </summary>
public sealed class PhalanxPower : UnderworldPower
{
    private sealed class Data
    {
        public bool TriggeredThisTurn;
    }

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side == CombatSide.Player)
        {
            GetInternalData<Data>().TriggeredThisTurn = false;
        }

        return Task.CompletedTask;
    }

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target == base.Owner && props.IsPoweredAttack() && !GetInternalData<Data>().TriggeredThisTurn)
        {
            return 0.5m;
        }

        return 1m;
    }

    public override Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        if (target == base.Owner && props.IsPoweredAttack() && !GetInternalData<Data>().TriggeredThisTurn)
        {
            GetInternalData<Data>().TriggeredThisTurn = true;
            Flash();
        }

        return Task.CompletedTask;
    }
}
