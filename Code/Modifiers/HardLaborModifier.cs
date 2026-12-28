using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace UnderworldIncursion.Code.Modifiers;

/// <summary>
/// Pact of Punishment — Hard Labor (+1 Heat).
/// All enemies deal +20% attack damage.
/// </summary>
public sealed class HardLaborModifier : UnderworldModifier
{
    public override int SortOrder => 11;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != null && dealer.IsEnemy && props.IsPoweredAttack())
        {
            return 1.20m;
        }

        return 1m;
    }
}
