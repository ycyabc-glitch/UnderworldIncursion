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
/// Act 2 Elite duo partner (with Megagorgon).
/// Ascends to charge up Strength and Block before slamming down with crushing damage.
/// </summary>
public sealed class SkullCrusher : CustomMonsterModel
{
    public override string? CustomVisualPath => "skull_crusher.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 96, 88);

    public override int MaxInitialHp => MinInitialHp;

    private int AscendBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 16, 14);

    private int SkyCrushDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 29, 26);

    private int RecoverBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 10, 8);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Stone;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState ascend = new("ASCEND", AscendMove, new DefendIntent(), new BuffIntent());
        MoveState skyCrush = new("SKY_CRUSH", SkyCrushMove, new SingleAttackIntent(SkyCrushDamage));
        MoveState recover = new("RECOVER", RecoverMove, new DefendIntent());

        ascend.FollowUpState = skyCrush;
        skyCrush.FollowUpState = recover;
        recover.FollowUpState = ascend;

        return new MonsterMoveStateMachine([ascend, skyCrush, recover], ascend);
    }

    private async Task AscendMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(base.Creature, AscendBlock, ValueProp.Move, null);
        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), base.Creature, 2m, base.Creature, null);
    }

    private async Task SkyCrushMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SkyCrushDamage)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task RecoverMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(base.Creature, RecoverBlock, ValueProp.Move, null);
    }
}
