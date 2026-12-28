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
using UnderworldIncursion.Code.Config;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Lernie, the Bone Hydra — Act 2 (Hive) Boss.
/// Rolls 1 of 4 main-head variants at combat start (Magma / Venom / Wave / Fury).
/// At 66% and 33% HP, becomes invulnerable via HydraShellPower and summons 3 Hydra Heads
/// (4 on Phase 3 Extreme Measures). Defeating all heads shatters the shell, Stuns Lernie, and grants +2 Strength.
/// </summary>
public sealed class BoneHydra : CustomMonsterModel
{
    private bool _triggeredPhaseTwo;
    private bool _triggeredPhaseThree;

    public override string? CustomVisualPath => "bone_hydra.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 365, 340);

    public override int MaxInitialHp => MinInitialHp;

    private int HeadSlamDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 25, 22);

    private int MultiBiteDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 9, 8);

    private int MagmaBreathDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 17, 15);

    private int ShellBreathDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 10, 8);

    private int RoarBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 20, 16);

    private static bool IsExtremeMeasuresEnabled =>
        UnderworldConfig.AlwaysExtremeMeasures || RunManager.Instance.HasAscension(AscensionLevel.DoubleBoss);

    private bool IsShelled => base.Creature.HasPower<HydraShellPower>();

    private bool ShouldTriggerPhaseTwo =>
        !_triggeredPhaseTwo && !IsShelled && base.Creature.CurrentHp <= (base.Creature.MaxHp * 2) / 3;

    private bool ShouldTriggerPhaseThree =>
        _triggeredPhaseTwo && !_triggeredPhaseThree && !IsShelled && base.Creature.CurrentHp <= base.Creature.MaxHp / 3;

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Stone;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        PlayerChoiceContext ctx = new ThrowingPlayerChoiceContext();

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

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState headSlam = new("HEAD_SLAM", HeadSlamMove, new SingleAttackIntent(HeadSlamDamage));
        MoveState multiBite = new("MULTI_BITE", MultiBiteMove, new MultiAttackIntent(MultiBiteDamage, 3));
        MoveState magmaBreath = new("MAGMA_BREATH", MagmaBreathMove, new SingleAttackIntent(MagmaBreathDamage), new StatusIntent(2));
        MoveState hydraRoar = new("HYDRA_ROAR", HydraRoarMove, new BuffIntent(), new DefendIntent());

        MoveState summonPhaseTwo = new("SUMMON_HEADS", SummonPhaseTwoMove, new SummonIntent(), new BuffIntent());
        MoveState summonPhaseThree = new("SUMMON_HEADS_FINAL", SummonPhaseThreeMove, new SummonIntent(), new BuffIntent());

        AbstractIntent[] shellIntents = IsExtremeMeasuresEnabled
            ? [new SingleAttackIntent(ShellBreathDamage), new StatusIntent(1)]
            : [new SingleAttackIntent(ShellBreathDamage)];
        MoveState shellBreath = new("SHELL_BREATH", ShellBreathMove, shellIntents);

        ConditionalBranchState afterSlam = CreateBranch("AFTER_SLAM", shellBreath, summonPhaseTwo, summonPhaseThree, multiBite);
        ConditionalBranchState afterBite = CreateBranch("AFTER_BITE", shellBreath, summonPhaseTwo, summonPhaseThree, magmaBreath);
        ConditionalBranchState afterBreath = CreateBranch("AFTER_BREATH", shellBreath, summonPhaseTwo, summonPhaseThree, hydraRoar);
        ConditionalBranchState afterRoar = CreateBranch("AFTER_ROAR", shellBreath, summonPhaseTwo, summonPhaseThree, headSlam);
        ConditionalBranchState afterShell = CreateBranch("AFTER_SHELL", shellBreath, summonPhaseTwo, summonPhaseThree, headSlam);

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
        branch.AddState(shellMove, () => IsShelled);
        branch.AddState(phaseTwoMove, () => ShouldTriggerPhaseTwo);
        branch.AddState(phaseThreeMove, () => ShouldTriggerPhaseThree);
        branch.AddState(normalNext, () => !IsShelled && !ShouldTriggerPhaseTwo && !ShouldTriggerPhaseThree);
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
        _triggeredPhaseTwo = true;
        await SummonHydraHeads(extraExtremeHead: false);
    }

    private async Task SummonPhaseThreeMove(IReadOnlyList<Creature> targets)
    {
        _triggeredPhaseThree = true;
        await SummonHydraHeads(extraExtremeHead: IsExtremeMeasuresEnabled);
    }

    private async Task SummonHydraHeads(bool extraExtremeHead)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.summon");
        TalkCmd.Play(line, base.Creature, VfxColor.Red);

        await PowerCmd.Apply<HydraShellPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);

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
