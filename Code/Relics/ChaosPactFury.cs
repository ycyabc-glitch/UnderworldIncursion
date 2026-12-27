using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace UnderworldIncursion.Code.Relics;

/// <summary>
/// Chaos Boon (Fury):
/// Curse (3 combats): Enemies start combat with +1 Strength.
/// Reward: Obtain 1 random Relic.
/// </summary>
public sealed class ChaosPactFury : ChaosPactBaseRelic
{
    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!IsCurseActive || side != CombatSide.Player || combatState.RoundNumber != 1)
        {
            return;
        }

        List<Creature> aliveEnemies = combatState.Enemies.Where(e => e.IsAlive).ToList();
        if (aliveEnemies.Count == 0)
        {
            return;
        }

        Flash();
        await PowerCmd.Apply<StrengthPower>(
            new ThrowingPlayerChoiceContext(),
            aliveEnemies,
            1m,
            null,
            null);
    }

    protected override async Task GrantChaosReward()
    {
        RelicModel rewardRelic = RelicFactory.PullNextRelicFromFront(base.Owner).ToMutable();
        await RelicCmd.Obtain(rewardRelic, base.Owner);
    }
}
