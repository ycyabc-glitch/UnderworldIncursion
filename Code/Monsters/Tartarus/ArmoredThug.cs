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

namespace UnderworldIncursion.Code.Monsters.Tartarus;

/// <summary>
/// Act 1 Tartarus Elite. Begins combat with persistent Armor (Block that never expires).
/// Breaking its Armor Stuns it for 1 turn, mirroring Hades armored enemy hitstun.
/// </summary>
public sealed class ArmoredThug : CustomMonsterModel
{
    public override string? CustomVisualPath => "armored_thug.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 90, 80);

    public override int MaxInitialHp => MinInitialHp;

    private int StartingArmor => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 30, 25);

    private int CrushingBlowDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 25, 22);

    private int SweepDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 12, 10);

    private int FortifyArmor => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 15, 12);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.ArmorBig;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<UnderworldArmorPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
        await CreatureCmd.GainBlock(base.Creature, StartingArmor, ValueProp.Unpowered, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState crushingBlow = new("CRUSHING_BLOW", CrushingBlowMove, new SingleAttackIntent(CrushingBlowDamage));
        MoveState sweep = new("SWEEP", SweepMove, new SingleAttackIntent(SweepDamage), new DebuffIntent());
        MoveState fortify = new("FORTIFY", FortifyMove, new DefendIntent());

        crushingBlow.FollowUpState = sweep;
        sweep.FollowUpState = fortify;
        fortify.FollowUpState = crushingBlow;

        return new MonsterMoveStateMachine([crushingBlow, sweep, fortify], crushingBlow);
    }

    private async Task CrushingBlowMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(CrushingBlowDamage)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task SweepMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SweepDamage)
            .FromMonster(this)
            .Execute(null);
        await PowerCmd.Apply<VulnerablePower>(new ThrowingPlayerChoiceContext(), targets, 1m, base.Creature, null);
    }

    private async Task FortifyMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(base.Creature, FortifyArmor, ValueProp.Move, null);
    }
}
