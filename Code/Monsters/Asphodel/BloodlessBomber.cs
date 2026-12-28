using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Audio;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Cards;
using UnderworldIncursion.Code.Extensions;

namespace UnderworldIncursion.Code.Monsters.Asphodel;

/// <summary>
/// Asphodel skeleton grenadier. Shuffles Magma into the player's discard pile and ramps Strength.
/// Cycle: Magma Bomb (12/14 + 1 Magma) -> Reload (Block 10 + 1 Strength) -> Double Toss (7x2 / 8x2) -> repeat.
/// </summary>
public sealed class BloodlessBomber : CustomMonsterModel
{
    public override string? CustomVisualPath => "bloodless_bomber.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 52, 48);

    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 58, 54);

    private int MagmaBombDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 14, 12);

    private int ReloadBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 12, 10);

    private int DoubleTossDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 8, 7);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Stone;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState magmaBomb = new("MAGMA_BOMB", MagmaBombMove, new SingleAttackIntent(MagmaBombDamage), new StatusIntent(1));
        MoveState reload = new("RELOAD", ReloadMove, new DefendIntent(), new BuffIntent());
        MoveState doubleToss = new("DOUBLE_TOSS", DoubleTossMove, new MultiAttackIntent(DoubleTossDamage, 2));

        magmaBomb.FollowUpState = reload;
        reload.FollowUpState = doubleToss;
        doubleToss.FollowUpState = magmaBomb;

        return new MonsterMoveStateMachine([magmaBomb, reload, doubleToss], magmaBomb);
    }

    private async Task MagmaBombMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(MagmaBombDamage)
            .FromMonster(this)
            .Execute(null);
        await CardPileCmd.AddToCombatAndPreview<Magma>(targets, PileType.Discard, 1, null);
    }

    private async Task ReloadMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(base.Creature, ReloadBlock, ValueProp.Move, null);
        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
    }

    private async Task DoubleTossMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(DoubleTossDamage)
            .WithHitCount(2)
            .FromMonster(this)
            .Execute(null);
    }
}
