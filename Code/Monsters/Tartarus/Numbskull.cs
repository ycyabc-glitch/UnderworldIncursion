using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Audio;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using UnderworldIncursion.Code.Extensions;

namespace UnderworldIncursion.Code.Monsters.Tartarus;

/// <summary>
/// Swarming Tartarus skull fodder. Continuously headbutts for small damage.
/// </summary>
public sealed class Numbskull : CustomMonsterModel
{
    public override string? CustomVisualPath => "numbskull.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 13, 11);

    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 16, 14);

    private int HeadbuttDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 6, 5);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Stone;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState headbutt = new("HEADBUTT", HeadbuttMove, new SingleAttackIntent(HeadbuttDamage));
        headbutt.FollowUpState = headbutt;
        return new MonsterMoveStateMachine([headbutt], headbutt);
    }

    private async Task HeadbuttMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(HeadbuttDamage)
            .FromMonster(this)
            .Execute(null);
    }
}
