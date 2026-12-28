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

namespace UnderworldIncursion.Code.Monsters.Elysium;

/// <summary>
/// Elysium mini suicide chariot. Attacks lightly on Turn 1, then self-destructs for heavy damage on Turn 2.
/// Defeating it before Turn 2 prevents the explosion.
/// </summary>
public sealed class Flamewheel : CustomMonsterModel
{
    public override string? CustomVisualPath => "flamewheel.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 40, 36);

    public override int MaxInitialHp => MinInitialHp;

    private int AccelerateDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 10, 8);

    private int SelfDestructDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 25, 22);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Armor;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState accelerate = new("ACCELERATE", AccelerateMove, new SingleAttackIntent(AccelerateDamage));
        MoveState selfDestruct = new("SELF_DESTRUCT", SelfDestructMove, new SingleAttackIntent(SelfDestructDamage));

        accelerate.FollowUpState = selfDestruct;
        selfDestruct.FollowUpState = selfDestruct;

        return new MonsterMoveStateMachine([accelerate, selfDestruct], accelerate);
    }

    private async Task AccelerateMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(AccelerateDamage)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task SelfDestructMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SelfDestructDamage)
            .FromMonster(this)
            .Execute(null);

        if (base.Creature.IsAlive)
        {
            await CreatureCmd.Kill(base.Creature, force: true);
        }
    }
}
