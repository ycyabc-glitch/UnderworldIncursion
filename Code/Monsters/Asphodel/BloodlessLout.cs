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

namespace UnderworldIncursion.Code.Monsters.Asphodel;

/// <summary>
/// Asphodel heavy leaping bruiser. Telegraphs a devastating leap slam while scaling Strength.
/// Cycle: Leap Prep (Block 8 + 2 Strength) -> Magma Slam (22/25) -> Punch (11/13) -> repeat.
/// </summary>
public sealed class BloodlessLout : CustomMonsterModel
{
    public override string? CustomVisualPath => "bloodless_lout.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 68, 62);

    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 74, 68);

    private int PrepBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 10, 8);

    private int MagmaSlamDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 25, 22);

    private int PunchDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 13, 11);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Stone;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState leapPrep = new("LEAP_PREP", LeapPrepMove, new DefendIntent(), new BuffIntent());
        MoveState magmaSlam = new("MAGMA_SLAM", MagmaSlamMove, new SingleAttackIntent(MagmaSlamDamage));
        MoveState punch = new("PUNCH", PunchMove, new SingleAttackIntent(PunchDamage));

        leapPrep.FollowUpState = magmaSlam;
        magmaSlam.FollowUpState = punch;
        punch.FollowUpState = leapPrep;

        return new MonsterMoveStateMachine([leapPrep, magmaSlam, punch], leapPrep);
    }

    private async Task LeapPrepMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(base.Creature, PrepBlock, ValueProp.Move, null);
        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), base.Creature, 2m, base.Creature, null);
    }

    private async Task MagmaSlamMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(MagmaSlamDamage)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task PunchMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(PunchDamage)
            .FromMonster(this)
            .Execute(null);
    }
}
