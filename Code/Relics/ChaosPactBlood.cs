using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace UnderworldIncursion.Code.Relics;

/// <summary>
/// Chaos Boon (Blood):
/// Curse (3 combats): Lose 1 HP at the start of each of your turns.
/// Reward: Gain +10 Max HP.
/// </summary>
public sealed class ChaosPactBlood : ChaosPactBaseRelic
{
    public const int MaxHpReward = 10;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Combats", DefaultCurseCombats),
        new MaxHpVar(MaxHpReward)
    ];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (!IsCurseActive || player != base.Owner || !player.Creature.IsAlive)
        {
            return;
        }

        Flash();
        await CreatureCmd.Damage(
            choiceContext,
            player.Creature,
            1m,
            ValueProp.Unblockable | ValueProp.Unpowered,
            null,
            null);
    }

    protected override async Task GrantChaosReward()
    {
        await CreatureCmd.GainMaxHp(base.Owner.Creature, base.DynamicVars.MaxHp.BaseValue);
    }
}
