using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Audio;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Helpers;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Lord Hades ([REDACTED]) — Ultimate Underworld Boss.
/// Phase 1 (350/380 HP): Gigaros Cast (Boiling Blood), Shadow Step (Lurk), Spin Sweep (36/40), Skull Bombs.
/// Phase 2 (Full rebirth to 350/380 HP): Brimstone Lasers (4x7 / 5x7), Stygian Urns, Heavy Sweep + Boiling Blood.
/// Extreme Measures 4 (Third bar 200/220 HP): Pitch Darkness (HiddenIntent), Cerberus Phantom Charge (12x3 / 14x3).
/// </summary>
public sealed class LordHades : CustomMonsterModel
{
    private int _respawns;
    private MoveState? _rebirthState;

    public override string? CustomVisualPath => "lord_hades.tscn".MonsterScenePath();

    private int Phase1Hp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 380, 350);

    private int Phase2Hp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 380, 350);

    private int Phase3Hp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 220, 200);

    private int MaxRespawns => PactHelper.IsExtremeMeasuresActive() ? 2 : 1;

    public override int MinInitialHp => Phase1Hp;

    public override int MaxInitialHp => Phase1Hp;

    public override bool ShouldDisappearFromDoom => _respawns >= MaxRespawns;

    private int CastDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 25, 22);

    private int ShadowBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 22, 18);

    private int SpinSweepDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 40, 36);

    private int BrimstoneDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 5, 4);

    private const int BrimstoneHits = 7;

    private int UrnSummonBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 18, 15);

    private int Phase2SweepDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 32, 28);

    private int DarknessDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 18, 16);

    private int CerberusDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 14, 12);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.ArmorBig;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();

        TalkCmd.Play(L10NMonsterLookup($"{Id.Entry}.banter.intro"), base.Creature, VfxColor.Red);

        await PowerCmd.Apply<HadesRebirthPower>(
            new ThrowingPlayerChoiceContext(),
            base.Creature,
            MaxRespawns,
            base.Creature,
            null);
    }

    /// <summary>
    /// Called by <see cref="HadesRebirthPower"/> when Hades's current HP bar is depleted.
    /// Forces the Rebirth transition state before combat can end.
    /// </summary>
    public Task TriggerRebirthState()
    {
        if (_rebirthState != null)
        {
            TalkCmd.Play(L10NMonsterLookup($"{Id.Entry}.banter.downed"), base.Creature, VfxColor.Red);
            SetMoveImmediate(_rebirthState, forceTransition: true);
        }

        return Task.CompletedTask;
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        _rebirthState = new MoveState("REBIRTH_MOVE", RebirthMove, new HealIntent(), new BuffIntent())
        {
            MustPerformOnceBeforeTransitioning = true
        };

        // Phase 1 moves
        MoveState gigarosCast = new("GIGAROS_CAST", GigarosCastMove, new SingleAttackIntent(CastDamage), new DebuffIntent(strong: true));
        MoveState shadowStep = new("SHADOW_STEP", ShadowStepMove, new BuffIntent(), new DefendIntent());
        MoveState spinSweep = new("SPIN_SWEEP", SpinSweepMove, new SingleAttackIntent(SpinSweepDamage));
        MoveState summonSkulls = new("SUMMON_SKULLS", SummonSkullsMove, new SummonIntent());

        gigarosCast.FollowUpState = shadowStep;
        shadowStep.FollowUpState = spinSweep;
        spinSweep.FollowUpState = summonSkulls;
        summonSkulls.FollowUpState = gigarosCast;

        // Phase 2 moves
        MoveState brimstoneP2 = new("BRIMSTONE_LASERS", BrimstoneLasersMove, new MultiAttackIntent(BrimstoneDamage, BrimstoneHits));
        MoveState summonUrns = new("SUMMON_URNS", SummonUrnsMove, new SummonIntent(), new DefendIntent());
        MoveState sweepP2 = new("GIGAROS_SWEEP_P2", Phase2SweepMove, new SingleAttackIntent(Phase2SweepDamage), new DebuffIntent(strong: true));

        brimstoneP2.FollowUpState = summonUrns;
        summonUrns.FollowUpState = sweepP2;
        sweepP2.FollowUpState = brimstoneP2;

        // Phase 3 (EM4 only) moves
        MoveState em4Darkness = new("EM4_DARKNESS", Em4DarknessMove, new HiddenIntent());
        MoveState em4Cerberus = new("EM4_CERBERUS_CALL", Em4CerberusCallMove, new MultiAttackIntent(CerberusDamage, 3), new DebuffIntent(strong: true));
        MoveState brimstoneP3 = new("BRIMSTONE_LASERS_P3", BrimstoneLasersMove, new MultiAttackIntent(BrimstoneDamage, BrimstoneHits));

        em4Darkness.FollowUpState = em4Cerberus;
        em4Cerberus.FollowUpState = brimstoneP3;
        brimstoneP3.FollowUpState = em4Darkness;

        // Route after Rebirth based on phase count
        ConditionalBranchState reviveBranch = new("REVIVE_BRANCH");
        reviveBranch.AddState(brimstoneP2, () => _respawns < 2);
        reviveBranch.AddState(em4Darkness, () => _respawns >= 2);
        _rebirthState.FollowUpState = reviveBranch;

        return new MonsterMoveStateMachine(
            [
                _rebirthState, reviveBranch,
                gigarosCast, shadowStep, spinSweep, summonSkulls,
                brimstoneP2, summonUrns, sweepP2,
                em4Darkness, em4Cerberus, brimstoneP3
            ],
            gigarosCast);
    }

    private async Task RebirthMove(IReadOnlyList<Creature> targets)
    {
        _respawns++;
        NGame.Instance?.ScreenShake(ShakeStrength.Strong, ShakeDuration.Normal, 180f);

        HadesRebirthPower? rebirthPower = base.Creature.GetPower<HadesRebirthPower>();
        rebirthPower?.CompleteRevive();

        // Cleanse all Debuffs on phase transition.
        List<PowerModel> debuffs = base.Creature.Powers
            .Where(p => p.Type == PowerType.Debuff)
            .ToList();
        foreach (PowerModel debuff in debuffs)
        {
            await PowerCmd.Remove(debuff);
        }

        int baseTargetHp = _respawns == 1 ? Phase2Hp : Phase3Hp;
        decimal scaledHp = Creature.ScaleHpForMultiplayer(
            baseTargetHp,
            base.CombatState.Encounter,
            base.CombatState.Players.Count,
            base.CombatState.RunState.CurrentActIndex);

        await CreatureCmd.SetMaxHp(base.Creature, scaledHp);
        await CreatureCmd.Heal(base.Creature, scaledHp);

        if (_respawns == 1)
        {
            TalkCmd.Play(L10NMonsterLookup($"{Id.Entry}.banter.phase_two"), base.Creature, VfxColor.Red);
        }
        else
        {
            TalkCmd.Play(L10NMonsterLookup($"{Id.Entry}.banter.phase_three"), base.Creature, VfxColor.Purple);
        }

        if (rebirthPower != null)
        {
            if (_respawns >= MaxRespawns)
            {
                await PowerCmd.Remove(rebirthPower);
            }
            else
            {
                await PowerCmd.Decrement(rebirthPower);
            }
        }
    }

    private async Task GigarosCastMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(CastDamage)
            .FromMonster(this)
            .Execute(null);
        await PowerCmd.Apply<BoilingBloodPower>(new ThrowingPlayerChoiceContext(), targets, 2m, base.Creature, null);
    }

    private async Task ShadowStepMove(IReadOnlyList<Creature> targets)
    {
        TalkCmd.Play(L10NMonsterLookup($"{Id.Entry}.banter.shadow"), base.Creature, VfxColor.Purple);
        await PowerCmd.Apply<LurkPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
        await CreatureCmd.GainBlock(base.Creature, ShadowBlock, ValueProp.Move, null);
    }

    private async Task SpinSweepMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SpinSweepDamage)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task SummonSkullsMove(IReadOnlyList<Creature> targets)
    {
        for (int i = 0; i < 2; i++)
        {
            string? slot = base.CombatState.Encounter?.GetNextSlot(base.CombatState);
            await CreatureCmd.Add<HadesSkullBomb>(base.CombatState, string.IsNullOrEmpty(slot) ? null : slot);
        }
    }

    private async Task BrimstoneLasersMove(IReadOnlyList<Creature> targets)
    {
        TalkCmd.Play(L10NMonsterLookup($"{Id.Entry}.banter.brimstone"), base.Creature, VfxColor.Red);
        await DamageCmd.Attack(BrimstoneDamage)
            .WithHitCount(BrimstoneHits)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task SummonUrnsMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(base.Creature, UrnSummonBlock, ValueProp.Move, null);
        for (int i = 0; i < 2; i++)
        {
            string? slot = base.CombatState.Encounter?.GetNextSlot(base.CombatState);
            await CreatureCmd.Add<StygianUrn>(base.CombatState, string.IsNullOrEmpty(slot) ? null : slot);
        }
    }

    private async Task Phase2SweepMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(Phase2SweepDamage)
            .FromMonster(this)
            .Execute(null);
        await PowerCmd.Apply<BoilingBloodPower>(new ThrowingPlayerChoiceContext(), targets, 2m, base.Creature, null);
    }

    private async Task Em4DarknessMove(IReadOnlyList<Creature> targets)
    {
        TalkCmd.Play(L10NMonsterLookup($"{Id.Entry}.banter.darkness"), base.Creature, VfxColor.Purple);
        await DamageCmd.Attack(DarknessDamage)
            .FromMonster(this)
            .Execute(null);

        PlayerChoiceContext ctx = new ThrowingPlayerChoiceContext();
        await PowerCmd.Apply<WeakPower>(ctx, targets, 2m, base.Creature, null);
        await PowerCmd.Apply<LurkPower>(ctx, base.Creature, 1m, base.Creature, null);
    }

    private async Task Em4CerberusCallMove(IReadOnlyList<Creature> targets)
    {
        TalkCmd.Play(L10NMonsterLookup($"{Id.Entry}.banter.cerberus"), base.Creature, VfxColor.Red);
        NGame.Instance?.ScreenShake(ShakeStrength.Strong, ShakeDuration.Normal, 180f);

        await DamageCmd.Attack(CerberusDamage)
            .WithHitCount(3)
            .FromMonster(this)
            .Execute(null);
        await PowerCmd.Apply<VulnerablePower>(new ThrowingPlayerChoiceContext(), targets, 2m, base.Creature, null);
    }
}
