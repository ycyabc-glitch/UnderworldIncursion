using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Extensions;

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Hydra Head (Slammer): attacks for 14/16 and gains 8/10 Block.
/// </summary>
public sealed class HydraSlammerHead : HydraHeadBase
{
    public override string? CustomVisualPath => "hydra_slammer_head.tscn".MonsterScenePath();

    private int BashDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 16, 14);

    private int BashBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 10, 8);

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState headBash = new("HEAD_BASH", HeadBashMove, new SingleAttackIntent(BashDamage), new DefendIntent());
        headBash.FollowUpState = headBash;
        return new MonsterMoveStateMachine([headBash], headBash);
    }

    private async Task HeadBashMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(BashDamage)
            .FromMonster(this)
            .Execute(null);
        await CreatureCmd.GainBlock(base.Creature, BashBlock, ValueProp.Move, null);
    }
}
