using System.Collections.Generic;
using System.Linq;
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
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Helpers;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Theseus, Champion of Elysium — Act 3 Duo Boss alongside Asterius.
/// Features Aegis Guard, Champions' Fury, a random Olympian Call at &lt;= 50% HP (Zeus / Poseidon / Athena / Aphrodite),
/// and Extreme Measures 3 Macedonian Chariot (60/70 persistent Armor + 5x4 barrage until broken).
/// </summary>
public sealed class Theseus : CustomMonsterModel
{
    private enum OlympianPatron
    {
        Zeus = 0,
        Poseidon = 1,
        Athena = 2,
        Aphrodite = 3
    }

    private OlympianPatron _patron = OlympianPatron.Zeus;
    private bool _inChariot;
    private bool _callUnlocked;
    private bool _nextAfterCallIsSweep;

    public override string? CustomVisualPath => "theseus.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 230, 210);

    public override int MaxInitialHp => MinInitialHp;

    private int SpearThrowDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 18, 16);

    private int ShieldSweepDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 16, 14);

    private int ShieldSweepBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 16, 14);

    private int ChariotArmor => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 70, 60);

    private int ChariotBarrageDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 6, 5);

    private int ZeusDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 7, 6);

    private int PoseidonDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 20, 18);

    private int AthenaBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 30, 25);

    private static bool IsExtremeMeasuresEnabled => PactHelper.IsExtremeMeasuresActive();

    private bool IsChariotIntact => _inChariot && base.Creature.Block > 0;

    private bool IsOlympianCallActive
    {
        get
        {
            if (!_callUnlocked && base.Creature.CurrentHp <= base.Creature.MaxHp / 2)
            {
                _callUnlocked = true;
            }
            return _callUnlocked;
        }
    }

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Armor;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        PlayerChoiceContext ctx = new ThrowingPlayerChoiceContext();

        _patron = (OlympianPatron)base.RunRng.MonsterAi.NextInt(4);
        await PowerCmd.Apply<ChampionsFuryPower>(ctx, base.Creature, 1m, base.Creature, null);
        await PowerCmd.Apply<AegisGuardPower>(ctx, base.Creature, 1m, base.Creature, null);

        if (IsExtremeMeasuresEnabled)
        {
            _inChariot = true;
            await PowerCmd.Apply<UnderworldArmorPower>(ctx, base.Creature, 1m, base.Creature, null);
            await CreatureCmd.GainBlock(base.Creature, ChariotArmor, ValueProp.Unpowered, null);

            LocString chariotLine = L10NMonsterLookup($"{Id.Entry}.banter.chariot");
            TalkCmd.Play(chariotLine, base.Creature, VfxColor.Gold);
        }
    }

    public const string AfterChariotStateId = "AFTER_CHARIOT";

    /// <summary>
    /// Called by <see cref="UnderworldArmorPower"/> the moment the Chariot's Armor is broken.
    /// Recorded immediately so Block gained later (Aegis Guard, Duo Charge) cannot pass for an intact Chariot.
    /// </summary>
    public void BreakChariot()
    {
        _inChariot = false;
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState chariotBarrage = new("CHARIOT_BARRAGE", ChariotBarrageMove, new MultiAttackIntent(ChariotBarrageDamage, 4));
        MoveState spearThrow = new("SPEAR_THROW", SpearThrowMove, new SingleAttackIntent(SpearThrowDamage), new DebuffIntent());
        MoveState shieldSweep = new("SHIELD_SWEEP", ShieldSweepMove, new SingleAttackIntent(ShieldSweepDamage), new DefendIntent());

        MoveState callZeus = new("CALL_ZEUS", CallZeusMove, new MultiAttackIntent(ZeusDamage, 4));
        MoveState callPoseidon = new("CALL_POSEIDON", CallPoseidonMove, new SingleAttackIntent(PoseidonDamage), new StatusIntent(2));
        MoveState callAthena = new("CALL_ATHENA", CallAthenaMove, new DefendIntent());
        MoveState callAphrodite = new("CALL_APHRODITE", CallAphroditeMove, new DebuffIntent(strong: true));

        ConditionalBranchState callRouterAfterSpear = CreateCallRouter("CALL_AFTER_SPEAR", callZeus, callPoseidon, callAthena, callAphrodite);
        ConditionalBranchState callRouterAfterSweep = CreateCallRouter("CALL_AFTER_SWEEP", callZeus, callPoseidon, callAthena, callAphrodite);

        // Chariot stays active while Armor holds; once shattered, transition into normal foot combat.
        ConditionalBranchState afterChariot = new(AfterChariotStateId);
        afterChariot.AddState(chariotBarrage, () => IsChariotIntact);
        afterChariot.AddState(spearThrow, () => !IsChariotIntact);
        chariotBarrage.FollowUpState = afterChariot;

        // After Spear Throw: call patron every 2nd turn once <= 50% HP, else Shield Sweep.
        ConditionalBranchState afterSpear = new("AFTER_SPEAR");
        afterSpear.AddState(callRouterAfterSpear, () => IsOlympianCallActive);
        afterSpear.AddState(shieldSweep, () => !IsOlympianCallActive);
        spearThrow.FollowUpState = afterSpear;

        // After Shield Sweep: call patron every 2nd turn once <= 50% HP, else Spear Throw.
        ConditionalBranchState afterSweep = new("AFTER_SWEEP");
        afterSweep.AddState(callRouterAfterSweep, () => IsOlympianCallActive);
        afterSweep.AddState(spearThrow, () => !IsOlympianCallActive);
        shieldSweep.FollowUpState = afterSweep;

        // Alternate back between Shield Sweep and Spear Throw after each Olympian Call.
        ConditionalBranchState afterCall = new("AFTER_CALL");
        afterCall.AddState(shieldSweep, () => _nextAfterCallIsSweep);
        afterCall.AddState(spearThrow, () => !_nextAfterCallIsSweep);

        callZeus.FollowUpState = afterCall;
        callPoseidon.FollowUpState = afterCall;
        callAthena.FollowUpState = afterCall;
        callAphrodite.FollowUpState = afterCall;

        MonsterState initial = IsExtremeMeasuresEnabled ? chariotBarrage : spearThrow;

        return new MonsterMoveStateMachine(
            [
                chariotBarrage, spearThrow, shieldSweep,
                callZeus, callPoseidon, callAthena, callAphrodite,
                afterChariot, afterSpear, afterSweep,
                callRouterAfterSpear, callRouterAfterSweep, afterCall
            ],
            initial);
    }

    private ConditionalBranchState CreateCallRouter(
        string id,
        MoveState zeus,
        MoveState poseidon,
        MoveState athena,
        MoveState aphrodite)
    {
        ConditionalBranchState router = new(id);
        router.AddState(zeus, () => _patron == OlympianPatron.Zeus);
        router.AddState(poseidon, () => _patron == OlympianPatron.Poseidon);
        router.AddState(athena, () => _patron == OlympianPatron.Athena);
        router.AddState(aphrodite, () => _patron == OlympianPatron.Aphrodite);
        return router;
    }

    private async Task ChariotBarrageMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(ChariotBarrageDamage)
            .WithHitCount(4)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task SpearThrowMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SpearThrowDamage)
            .FromMonster(this)
            .Execute(null);
        await PowerCmd.Apply<WeakPower>(new ThrowingPlayerChoiceContext(), targets, 1m, base.Creature, null);
    }

    private async Task ShieldSweepMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(ShieldSweepDamage)
            .FromMonster(this)
            .Execute(null);
        await CreatureCmd.GainBlock(base.Creature, ShieldSweepBlock, ValueProp.Move, null);
    }

    private async Task CallZeusMove(IReadOnlyList<Creature> targets)
    {
        _nextAfterCallIsSweep = !_nextAfterCallIsSweep;
        TalkCmd.Play(L10NMonsterLookup($"{Id.Entry}.banter.call_zeus"), base.Creature, VfxColor.Gold);
        await DamageCmd.Attack(ZeusDamage)
            .WithHitCount(4)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task CallPoseidonMove(IReadOnlyList<Creature> targets)
    {
        _nextAfterCallIsSweep = !_nextAfterCallIsSweep;
        TalkCmd.Play(L10NMonsterLookup($"{Id.Entry}.banter.call_poseidon"), base.Creature, VfxColor.Cyan);
        await DamageCmd.Attack(PoseidonDamage)
            .FromMonster(this)
            .Execute(null);
        await CardPileCmd.AddToCombatAndPreview<Dazed>(targets, PileType.Discard, 2, null);
    }

    private async Task CallAthenaMove(IReadOnlyList<Creature> targets)
    {
        _nextAfterCallIsSweep = !_nextAfterCallIsSweep;
        TalkCmd.Play(L10NMonsterLookup($"{Id.Entry}.banter.call_athena"), base.Creature, VfxColor.Gold);
        foreach (Creature ally in base.CombatState.Enemies.Where(e => e.IsAlive))
        {
            await CreatureCmd.GainBlock(ally, AthenaBlock, ValueProp.Move, null);
        }
    }

    private async Task CallAphroditeMove(IReadOnlyList<Creature> targets)
    {
        _nextAfterCallIsSweep = !_nextAfterCallIsSweep;
        TalkCmd.Play(L10NMonsterLookup($"{Id.Entry}.banter.call_aphrodite"), base.Creature, VfxColor.Purple);
        PlayerChoiceContext ctx = new ThrowingPlayerChoiceContext();
        await PowerCmd.Apply<WeakPower>(ctx, targets, 2m, base.Creature, null);
        await PowerCmd.Apply<FrailPower>(ctx, targets, 2m, base.Creature, null);
    }
}
