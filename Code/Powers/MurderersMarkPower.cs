using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Monsters.Bosses;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Tisiphone's Murderer's Mark debuff.
/// Deals its stack count as unpowered damage at the end of the marked player's turn, then increases by +2.
/// Cleansed automatically if the player deals at least 20 unblocked damage to Tisiphone in a single turn.
/// </summary>
public sealed class MurderersMarkPower : UnderworldPower
{
    public const int CleanseThreshold = 20;
    public const int TurnIncrement = 2;

    private sealed class Data
    {
        public int DamageDealtThisTurn;
    }

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Threshold", CleanseThreshold),
        new DynamicVar("Increment", TurnIncrement)
    ];

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature == base.Owner)
        {
            GetInternalData<Data>().DamageDealtThisTurn = 0;
        }

        return Task.CompletedTask;
    }

    public override async Task AfterDamageGiven(
        PlayerChoiceContext choiceContext,
        Creature? dealer,
        DamageResult result,
        ValueProp props,
        Creature target,
        CardModel? cardSource)
    {
        if (dealer != base.Owner || result.UnblockedDamage <= 0)
        {
            return;
        }

        if (target.Monster is not Tisiphone tisiphone)
        {
            return;
        }

        Data data = GetInternalData<Data>();
        data.DamageDealtThisTurn += result.UnblockedDamage;
        if (data.DamageDealtThisTurn >= CleanseThreshold)
        {
            Flash();
            await PowerCmd.Remove(this);
            tisiphone.RefreshIntentsNow();
        }
    }

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(base.Owner) || !base.Owner.IsAlive)
        {
            return;
        }

        Flash();
        await CreatureCmd.Damage(choiceContext, base.Owner, base.Amount, ValueProp.Unpowered, null, null);

        if (base.Owner.IsAlive)
        {
            await PowerCmd.ModifyAmount(choiceContext, this, TurnIncrement, null, null);
        }
    }
}
