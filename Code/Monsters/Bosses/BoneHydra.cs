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
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Cards;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Helpers;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Lernie, the Bone Hydra — Act 2 (Hive) Boss.
/// Rolls 1 of 4 main-head variants at combat start (Magma / Venom / Wave / Fury).
/// HydraRegrowthPower stops HP loss at 66% and 33% HP and raises HydraShellPower on the spot; Lernie then spends
/// her next move summoning 3 Hydra Heads (4 on Phase 3 Extreme Measures). Defeating all heads shatters the shell, Stuns Lernie, and grants +2 Strength.
/// </summary>
public sealed class BoneHydra : CustomMonsterModel
{
    private const int TotalWaves = 2;

    // A wave is "locked" when its HP threshold is reached, and "summoned" once its Hydra Heads are on the field.
    private int _lockedWaves;
    private int _summonedWaves;
    private MoveState? _summonPhaseTwoMove;
    private MoveState? _summonPhaseThreeMove;

    public override string? CustomVisualPath => "bone_hydra.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 365, 340);

    public override int MaxInitialHp => MinInitialHp;

    private int HeadSlamDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 25, 22);

    private int MultiBiteDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 9, 8);

    private int MagmaBreathDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 17, 15);

    private int ShellBreathDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 10, 8);

    private int RoarBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 20, 16);

    private static bool IsExtremeMeasuresEnabled => PactHelper.IsExtremeMeasuresActive();

    private bool IsShelled => base.Creature.HasPower<HydraShellPower>();

    private int NextThresholdHp => _lockedWaves == 0
        ? (base.Creature.MaxHp * 2) / 3
        : base.Creature.MaxHp / 3;

    public const string AfterShellStateId = "AFTER_SHELL";

    private bool HasReachedNextThreshold =>
        _lockedWaves < TotalWaves && !IsShelled && base.Creature.CurrentHp <= NextThresholdHp;

    public bool CanLockNextWave => base.Creature.IsAlive && HasReachedNextThreshold;

    private bool ShouldSummonWave => _summonedWaves < _lockedWaves || HasReachedNextThreshold;

    private bool ShouldSummonPhaseTwo => ShouldSummonWave && _summonedWaves == 0;

    private bool ShouldSummonPhaseThree => ShouldSummonWave && _summonedWaves == 1;

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Stone;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        PlayerChoiceContext ctx = new ThrowingPlayerChoiceContext();

        await PowerCmd.Apply<HydraRegrowthPower>(ctx, base.Creature, TotalWaves, base.Creature, null);

        int variant = base.RunRng.MonsterAi.NextInt(4);
        switch (variant)
        {
            case 0:
                await PowerCmd.Apply<HydraMagmaHeadPower>(ctx, base.Creature, 1m, base.Creature, null);
                break;
            case 1:
                await PowerCmd.Apply<HydraVenomHeadPower>(ctx, base.Creature, 1m, base.Creature, null);
                break;
            case 2:
                await PowerCmd.Apply<HydraWaveHeadPower>(ctx, base.Creature, 1m, base.Creature, null);
                break;
            default:
                await PowerCmd.Apply<HydraFuryHeadPower>(ctx, base.Creature, 1m, base.Creature, null);
                await PowerCmd.Apply<StrengthPower>(ctx, base.Creature, 2m, base.Creature, null);
                break;
        }
    }

    /// <summary>
    /// Caps a single instance of HP loss so Lernie never drops below her next summon threshold.
    /// </summary>
    public decimal ClampHpLossToThreshold(decimal amount)
    {
        if (_lockedWaves >= TotalWaves)
        {
            return amount;
        }

        return Math.Min(amount, Math.Max(0m, base.Creature.CurrentHp - NextThresholdHp));
    }

    /// <summary>
    /// Called by <see cref="HydraRegrowthPower"/> after Lernie takes damage.
    /// On reaching a threshold, raises the shell immediately and switches her intent to the summon move.
    /// If the switch is refused (e.g. she is Stunned), AFTER_SHELL still routes straight to the summon afterwards.
    /// </summary>
    public async Task TryLockNextWave()
    {
        if (!CanLockNextWave)
        {
            return;
        }

        _lockedWaves++;
        await PowerCmd.Apply<HydraShellPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
        await SyncRegrowthStacksAsync();

        MoveState? summonMove = _lockedWaves == 1 ? _summonPhaseTwoMove : _summonPhaseThreeMove;
        if (summonMove != null)
        {
            SetMoveImmediate(summonMove, forceTransition: false);
        }
    }

    private async Task SyncRegrowthStacksAsync()
    {
        HydraRegrowthPower? regrowth = base.Creature.GetPower<HydraRegrowthPower>();
        if (regrowth == null)
        {
            return;
        }

        int remaining = Math.Max(0, TotalWaves - _lockedWaves);
        if (remaining <= 0)
        {
            await PowerCmd.Remove(regrowth);
            return;
        }

        while (regrowth.Amount > remaining)
        {
            await PowerCmd.Decrement(regrowth);
        }
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState headSlam = new("HEAD_SLAM", HeadSlamMove, new SingleAttackIntent(HeadSlamDamage));
        MoveState multiBite = new("MULTI_BITE", MultiBiteMove, new MultiAttackIntent(MultiBiteDamage, 3));
        MoveState magmaBreath = new("MAGMA_BREATH", MagmaBreathMove, new SingleAttackIntent(MagmaBreathDamage), new StatusIntent(2));
        MoveState hydraRoar = new("HYDRA_ROAR", HydraRoarMove, new BuffIntent(), new DefendIntent());

        MoveState summonPhaseTwo = new("SUMMON_HEADS", SummonPhaseTwoMove, new SummonIntent());
        MoveState summonPhaseThree = new("SUMMON_HEADS_FINAL", SummonPhaseThreeMove, new SummonIntent());
        _summonPhaseTwoMove = summonPhaseTwo;
        _summonPhaseThreeMove = summonPhaseThree;

        AbstractIntent[] shellIntents = IsExtremeMeasuresEnabled
            ? [new SingleAttackIntent(ShellBreathDamage), new StatusIntent(1)]
            : [new SingleAttackIntent(ShellBreathDamage)];
        MoveState shellBreath = new("SHELL_BREATH", ShellBreathMove, shellIntents);

        ConditionalBranchState afterSlam = CreateBranch("AFTER_SLAM", shellBreath, summonPhaseTwo, summonPhaseThree, multiBite);
        ConditionalBranchState afterBite = CreateBranch("AFTER_BITE", shellBreath, summonPhaseTwo, summonPhaseThree, magmaBreath);
        ConditionalBranchState afterBreath = CreateBranch("AFTER_BREATH", shellBreath, summonPhaseTwo, summonPhaseThree, hydraRoar);
        ConditionalBranchState afterRoar = CreateBranch("AFTER_ROAR", shellBreath, summonPhaseTwo, summonPhaseThree, headSlam);
        ConditionalBranchState afterShell = CreateBranch(AfterShellStateId, shellBreath, summonPhaseTwo, summonPhaseThree, headSlam);

        headSlam.FollowUpState = afterSlam;
        multiBite.FollowUpState = afterBite;
        magmaBreath.FollowUpState = afterBreath;
        hydraRoar.FollowUpState = afterRoar;
        summonPhaseTwo.FollowUpState = shellBreath;
        summonPhaseThree.FollowUpState = shellBreath;
        shellBreath.FollowUpState = afterShell;

        return new MonsterMoveStateMachine(
            [
                headSlam, multiBite, magmaBreath, hydraRoar,
                summonPhaseTwo, summonPhaseThree, shellBreath,
                afterSlam, afterBite, afterBreath, afterRoar, afterShell
            ],
            headSlam);
    }

    private ConditionalBranchState CreateBranch(
        string id,
        MoveState shellMove,
        MoveState phaseTwoMove,
        MoveState phaseThreeMove,
        MoveState normalNext)
    {
        ConditionalBranchState branch = new(id);
        branch.AddState(phaseTwoMove, () => ShouldSummonPhaseTwo);
        branch.AddState(phaseThreeMove, () => ShouldSummonPhaseThree);
        branch.AddState(shellMove, () => IsShelled && !ShouldSummonWave);
        branch.AddState(normalNext, () => !IsShelled && !ShouldSummonWave);
        return branch;
    }

    private async Task ApplyVariantAttackBonus(IReadOnlyList<Creature> targets)
    {
        if (base.Creature.HasPower<HydraMagmaHeadPower>())
        {
            await CardPileCmd.AddToCombatAndPreview<Magma>(targets, PileType.Discard, 1, null);
        }

        if (base.Creature.HasPower<HydraVenomHeadPower>())
        {
            await PowerCmd.Apply<WeakPower>(new ThrowingPlayerChoiceContext(), targets, 1m, base.Creature, null);
        }
    }

    private async Task HeadSlamMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(HeadSlamDamage)
            .FromMonster(this)
            .Execute(null);
        await ApplyVariantAttackBonus(targets);
    }

    private async Task MultiBiteMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(MultiBiteDamage)
            .WithHitCount(3)
            .FromMonster(this)
            .Execute(null);
        await ApplyVariantAttackBonus(targets);
    }

    private async Task MagmaBreathMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(MagmaBreathDamage)
            .FromMonster(this)
            .Execute(null);
        await CardPileCmd.AddToCombatAndPreview<Magma>(targets, PileType.Discard, 2, null);
        await ApplyVariantAttackBonus(targets);
    }

    private async Task HydraRoarMove(IReadOnlyList<Creature> targets)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.roar");
        TalkCmd.Play(line, base.Creature, VfxColor.Red);

        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), base.Creature, 2m, base.Creature, null);
        await CreatureCmd.GainBlock(base.Creature, RoarBlock, ValueProp.Move, null);
    }

    private async Task SummonPhaseTwoMove(IReadOnlyList<Creature> targets)
    {
        await SummonHydraHeads(wave: 1, extraExtremeHead: false);
    }

    private async Task SummonPhaseThreeMove(IReadOnlyList<Creature> targets)
    {
        await SummonHydraHeads(wave: 2, extraExtremeHead: IsExtremeMeasuresEnabled);
    }

    private async Task SummonHydraHeads(int wave, bool extraExtremeHead)
    {
        _lockedWaves = wave;
        _summonedWaves = wave;

        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.summon");
        TalkCmd.Play(line, base.Creature, VfxColor.Red);

        // Normally already raised by TryLockNextWave; covers HP changes that bypass the damage hooks.
        if (!IsShelled)
        {
            await PowerCmd.Apply<HydraShellPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
        }

        await SyncRegrowthStacksAsync();

        await SpawnHead<HydraMagmaHead>();
        await SpawnHead<HydraVenomHead>();
        await SpawnHead<HydraSlammerHead>();

        if (extraExtremeHead)
        {
            await SpawnHead<HydraVenomHead>();
        }
    }

    private async Task SpawnHead<T>() where T : HydraHeadBase
    {
        string? slot = base.CombatState.Encounter?.GetNextSlot(base.CombatState);
        await CreatureCmd.Add<T>(base.CombatState, string.IsNullOrEmpty(slot) ? null : slot);
    }

    private async Task ShellBreathMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(ShellBreathDamage)
            .FromMonster(this)
            .Execute(null);

        if (IsExtremeMeasuresEnabled)
        {
            await CardPileCmd.AddToCombatAndPreview<Magma>(targets, PileType.Draw, 1, null, CardPilePosition.Random);
        }
    }
}
