using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Audio;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Alecto — Fury of Rage.
/// Gains 1 Rage every time she loses HP (punishing multi-hit spam).
/// At 10 Rage, switches immediately to Blood Frenzy (5x5 / A9+: 6x5) and resets Rage.
/// </summary>
public sealed class Alecto : FuryBossBase
{
    private MoveState? _bloodFrenzyMove;

    public override string? CustomVisualPath => "alecto.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 235, 220);

    public override int MaxInitialHp => MinInitialHp;

    private int LashDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 13, 11);

    private int SweepDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 10, 8);

    private int BloodFrenzyDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 6, 5);

    private const int BloodFrenzyHits = 5;

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Flesh;

    private bool IsRageFull => base.Creature.GetPower<FuryRagePower>()?.IsFull == true;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<FuryRagePower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
    }

    /// <summary>
    /// Called by <see cref="FuryRagePower"/> when Rage reaches 10 during the player's turn.
    /// Switches Alecto's upcoming intent to Blood Frenzy immediately (respecting Stun).
    /// </summary>
    public void TryQueueBloodFrenzyImmediately()
    {
        if (_bloodFrenzyMove == null || !base.Creature.IsAlive)
        {
            return;
        }

        if (base.NextMove != _bloodFrenzyMove)
        {
            LocString line = L10NMonsterLookup($"{Id.Entry}.banter.enraged");
            TalkCmd.Play(line, base.Creature, VfxColor.Red);
            SetMoveImmediate(_bloodFrenzyMove, forceTransition: false);
        }
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState lash = new("LASH", LashMove, new SingleAttackIntent(LashDamage));
        MoveState roar = new("ROAR", RoarMove, new BuffIntent(), new DebuffIntent());
        MoveState sweep = new("SWEEP", SweepMove, new SingleAttackIntent(SweepDamage), new DebuffIntent());
        _bloodFrenzyMove = new MoveState("BLOOD_FRENZY", BloodFrenzyMove, new MultiAttackIntent(BloodFrenzyDamage, BloodFrenzyHits));

        ConditionalBranchState afterLash = CreateRageBranch("AFTER_LASH", _bloodFrenzyMove, roar);
        ConditionalBranchState afterRoar = CreateRageBranch("AFTER_ROAR", _bloodFrenzyMove, sweep);
        ConditionalBranchState afterSweep = CreateRageBranch("AFTER_SWEEP", _bloodFrenzyMove, lash);

        lash.FollowUpState = afterLash;
        roar.FollowUpState = afterRoar;
        sweep.FollowUpState = afterSweep;
        _bloodFrenzyMove.FollowUpState = lash;

        return new MonsterMoveStateMachine(
            [lash, roar, sweep, _bloodFrenzyMove, afterLash, afterRoar, afterSweep],
            lash);
    }

    private ConditionalBranchState CreateRageBranch(string id, MoveState frenzyMove, MoveState normalNext)
    {
        ConditionalBranchState branch = new(id);
        branch.AddState(frenzyMove, () => IsRageFull);
        branch.AddState(normalNext, () => !IsRageFull);
        return branch;
    }

    private async Task LashMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(LashDamage)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task RoarMove(IReadOnlyList<Creature> targets)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.roar");
        TalkCmd.Play(line, base.Creature, VfxColor.Red);

        base.Creature.GetPower<FuryRagePower>()?.AddRage(2, allowImmediateMoveSwitch: false);
        await PowerCmd.Apply<WeakPower>(new ThrowingPlayerChoiceContext(), targets, 2m, base.Creature, null);
    }

    private async Task SweepMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SweepDamage)
            .FromMonster(this)
            .Execute(null);
        await PowerCmd.Apply<VulnerablePower>(new ThrowingPlayerChoiceContext(), targets, 1m, base.Creature, null);
    }

    private async Task BloodFrenzyMove(IReadOnlyList<Creature> targets)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.blood_frenzy");
        TalkCmd.Play(line, base.Creature, VfxColor.Red);

        await DamageCmd.Attack(BloodFrenzyDamage)
            .WithHitCount(BloodFrenzyHits)
            .FromMonster(this)
            .Execute(null);

        base.Creature.GetPower<FuryRagePower>()?.ResetRage();
    }
}
