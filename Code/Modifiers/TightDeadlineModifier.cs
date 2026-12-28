using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace UnderworldIncursion.Code.Modifiers;

/// <summary>
/// Pact of Punishment — Tight Deadline (+2 Heat).
/// Starting on Round 9 of every combat, lose 5 HP at the start of each of your turns.
/// </summary>
public sealed class TightDeadlineModifier : UnderworldModifier
{
    public const int GraceRounds = 8;
    public const int OvertimeHpLoss = 5;

    public override int SortOrder => 12;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (!player.Creature.IsAlive)
        {
            return;
        }

        int round = player.Creature.CombatState?.RoundNumber ?? 0;
        if (round > GraceRounds)
        {
            await CreatureCmd.Damage(
                choiceContext,
                player.Creature,
                OvertimeHpLoss,
                ValueProp.Unblockable | ValueProp.Unpowered,
                null,
                null);
        }
    }
}
