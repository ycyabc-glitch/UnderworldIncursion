using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Audio;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Asphodel;

/// <summary>
/// Asphodel fire-breathing drake. Combines multi-hit breath with Lurk evasion.
/// Cycle: Scorching Gaze (1 Vulnerable + Block 10) -> Flame Breath (6x3 / 7x3) -> Submerge (Lurk 1 + Block 8) -> repeat.
/// </summary>
public sealed class Dracon : CustomMonsterModel
{
    public override string? CustomVisualPath => "dracon.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 58, 54);

    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 64, 60);

    private int GazeBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 12, 10);

    private int FlameBreathDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 7, 6);

    private int SubmergeBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 10, 8);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Flesh;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState scorchingGaze = new("SCORCHING_GAZE", ScorchingGazeMove, new DebuffIntent(), new DefendIntent());
        MoveState flameBreath = new("FLAME_BREATH", FlameBreathMove, new MultiAttackIntent(FlameBreathDamage, 3));
        MoveState submerge = new("SUBMERGE", SubmergeMove, new BuffIntent(), new DefendIntent());

        scorchingGaze.FollowUpState = flameBreath;
        flameBreath.FollowUpState = submerge;
        submerge.FollowUpState = scorchingGaze;

        return new MonsterMoveStateMachine([scorchingGaze, flameBreath, submerge], scorchingGaze);
    }

    private async Task ScorchingGazeMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<VulnerablePower>(new ThrowingPlayerChoiceContext(), targets, 1m, base.Creature, null);
        await CreatureCmd.GainBlock(base.Creature, GazeBlock, ValueProp.Move, null);
    }

    private async Task FlameBreathMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(FlameBreathDamage)
            .WithHitCount(3)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task SubmergeMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<LurkPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
        await CreatureCmd.GainBlock(base.Creature, SubmergeBlock, ValueProp.Move, null);
    }
}
