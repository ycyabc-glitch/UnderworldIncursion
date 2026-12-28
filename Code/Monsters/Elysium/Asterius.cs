using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Audio;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Encounters;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Bosses;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Elysium;

/// <summary>
/// Asterius, the Bull of Minos.
/// Appears both as a standalone Act 3 Elite (260/285 HP) and alongside Theseus in the Act 3 Boss fight (240/260 HP).
/// Easter egg: if the player defeated Asterius's Elite encounter earlier in the same run,
/// he enters the Boss fight already down to 80% HP with special dialogue!
/// </summary>
public sealed class Asterius : CustomMonsterModel
{
    public bool IsBossVariant { get; set; }

    public override string? CustomVisualPath => "asterius.tscn".MonsterScenePath();

    public override int MinInitialHp => IsBossVariant
        ? AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 260, 240)
        : AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 285, 260);

    public override int MaxInitialHp => MinInitialHp;

    private int AxeCleaveDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 20, 18);

    private int WhirlwindDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 11, 10);

    private int BullRushBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 22, 18);

    private int LeapSlamDamage => IsBossVariant
        ? AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 34, 30)
        : AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 38, 34);

    private int DuoChargeDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 25, 22);

    private int DuoChargeBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 18, 16);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Flesh;

    private bool IsTheseusAlive =>
        base.CombatState?.Enemies.Any(e => e.IsAlive && e.Monster is Theseus) == true;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();

        if (!IsBossVariant)
        {
            return;
        }

        await PowerCmd.Apply<ChampionsFuryPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);

        ModelId eliteEncounterId = ModelDb.Encounter<AsteriusElite>().Id;
        bool foughtEliteEarlier = base.CombatState.RunState.MapPointHistory
            .SelectMany(act => act)
            .SelectMany(entry => entry.Rooms)
            .Any(room => room.ModelId == eliteEncounterId);

        if (foughtEliteEarlier)
        {
            decimal reducedHp = Math.Max(1m, Math.Round(base.Creature.MaxHp * 0.80m));
            await CreatureCmd.SetCurrentHp(base.Creature, reducedHp);

            LocString line = L10NMonsterLookup($"{Id.Entry}.banter.rematch");
            TalkCmd.Play(line, base.Creature, VfxColor.Gold);
        }
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState axeCleave = new("AXE_CLEAVE", AxeCleaveMove, new SingleAttackIntent(AxeCleaveDamage), new DebuffIntent());
        MoveState whirlwind = new("WHIRLWIND", WhirlwindMove, new MultiAttackIntent(WhirlwindDamage, 3));
        MoveState leapSlam = new("LEAP_SLAM", LeapSlamMove, new SingleAttackIntent(LeapSlamDamage));

        if (!IsBossVariant)
        {
            MoveState bullRush = new("BULL_RUSH", BullRushMove, new DefendIntent(), new BuffIntent());
            axeCleave.FollowUpState = whirlwind;
            whirlwind.FollowUpState = bullRush;
            bullRush.FollowUpState = leapSlam;
            leapSlam.FollowUpState = axeCleave;

            return new MonsterMoveStateMachine([axeCleave, whirlwind, bullRush, leapSlam], axeCleave);
        }

        MoveState duoCharge = new("DUO_CHARGE", DuoChargeMove, new SingleAttackIntent(DuoChargeDamage), new DefendIntent());
        ConditionalBranchState thirdTurnBranch = new("THIRD_TURN_BRANCH");
        thirdTurnBranch.AddState(duoCharge, () => IsTheseusAlive);
        thirdTurnBranch.AddState(leapSlam, () => !IsTheseusAlive);

        axeCleave.FollowUpState = whirlwind;
        whirlwind.FollowUpState = thirdTurnBranch;
        duoCharge.FollowUpState = axeCleave;
        leapSlam.FollowUpState = axeCleave;

        return new MonsterMoveStateMachine(
            [axeCleave, whirlwind, duoCharge, leapSlam, thirdTurnBranch],
            axeCleave);
    }

    private async Task AxeCleaveMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(AxeCleaveDamage)
            .FromMonster(this)
            .Execute(null);
        await PowerCmd.Apply<VulnerablePower>(new ThrowingPlayerChoiceContext(), targets, 1m, base.Creature, null);
    }

    private async Task WhirlwindMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(WhirlwindDamage)
            .WithHitCount(3)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task BullRushMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(base.Creature, BullRushBlock, ValueProp.Move, null);
        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), base.Creature, 2m, base.Creature, null);
    }

    private async Task LeapSlamMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(LeapSlamDamage)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task DuoChargeMove(IReadOnlyList<Creature> targets)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.duo_charge");
        TalkCmd.Play(line, base.Creature, VfxColor.Gold);

        await DamageCmd.Attack(DuoChargeDamage)
            .FromMonster(this)
            .Execute(null);

        foreach (Creature ally in base.CombatState.Enemies.Where(e => e.IsAlive))
        {
            await CreatureCmd.GainBlock(ally, DuoChargeBlock, ValueProp.Move, null);
        }
    }
}
