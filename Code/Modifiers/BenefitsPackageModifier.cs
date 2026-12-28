using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Modifiers;

/// <summary>
/// Pact of Punishment — Benefits Package (+2 Heat).
/// Every Elite enemy starts combat with 1 random Underworld perk:
/// +20 Underworld Armor, +2 Strength, or 2 stacks of Lurk.
/// </summary>
public sealed class BenefitsPackageModifier : UnderworldModifier
{
    public override int SortOrder => 13;

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != CombatSide.Player || combatState.RoundNumber != 1)
        {
            return;
        }

        if (combatState.Encounter?.RoomType != RoomType.Elite)
        {
            return;
        }

        List<Creature> aliveElites = combatState.Enemies.Where(e => e.IsAlive).ToList();
        PlayerChoiceContext ctx = new ThrowingPlayerChoiceContext();

        for (int i = 0; i < aliveElites.Count; i++)
        {
            Creature elite = aliveElites[i];
            int perk = (int)((combatState.RunState.Rng.Seed + (ulong)combatState.RunState.TotalFloor + (ulong)i) % 3);

            switch (perk)
            {
                case 0:
                    await PowerCmd.Apply<UnderworldArmorPower>(ctx, elite, 1m, elite, null);
                    await CreatureCmd.GainBlock(elite, 20m, ValueProp.Unpowered, null);
                    break;
                case 1:
                    await PowerCmd.Apply<StrengthPower>(ctx, elite, 2m, elite, null);
                    break;
                default:
                    await PowerCmd.Apply<LurkPower>(ctx, elite, 2m, elite, null);
                    break;
            }
        }
    }
}
