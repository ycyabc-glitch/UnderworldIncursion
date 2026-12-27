using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Audio;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Extensions;

namespace UnderworldIncursion.Code.Monsters.Tartarus;

/// <summary>
/// Tartarus heavy club-wielding shade. Telegraphs its heavy slam with a wind-up turn.
/// Cycle: Charge Up (Block 6/8) -> Heavy Slam (18/20) -> Swipe (8/9) -> repeat.
/// </summary>
public sealed class WretchedThug : CustomMonsterModel
{
    public override string? CustomVisualPath => "wretched_thug.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 46, 42);

    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 50, 46);

    private int ChargeBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 8, 6);

    private int HeavySlamDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 20, 18);

    private int SwipeDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 9, 8);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Stone;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState chargeUp = new("CHARGE_UP", ChargeUpMove, new DefendIntent());
        MoveState heavySlam = new("HEAVY_SLAM", HeavySlamMove, new SingleAttackIntent(HeavySlamDamage));
        MoveState swipe = new("SWIPE", SwipeMove, new SingleAttackIntent(SwipeDamage));

        chargeUp.FollowUpState = heavySlam;
        heavySlam.FollowUpState = swipe;
        swipe.FollowUpState = chargeUp;

        return new MonsterMoveStateMachine([chargeUp, heavySlam, swipe], chargeUp);
    }

    private async Task ChargeUpMove(IReadOnlyList<Creature> targets)
    {
        LocString banter = L10NMonsterLookup($"{Id.Entry}.banter.charge");
        TalkCmd.Play(banter, base.Creature, VfxColor.Gold);
        await CreatureCmd.GainBlock(base.Creature, ChargeBlock, ValueProp.Move, null);
    }

    private async Task HeavySlamMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(HeavySlamDamage)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task SwipeMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SwipeDamage)
            .FromMonster(this)
            .Execute(null);
    }
}
