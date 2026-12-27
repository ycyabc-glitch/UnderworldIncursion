using System.Collections.Generic;
using System.Threading.Tasks;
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
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Tartarus;

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Megaera — Whip &amp; Hellfire.
/// Cycle: Whip Lash (6x2, becomes 6x3 in Phase 2) -> Hellfire (14 + 1 Burn) -> Whip Lash -> Glare (+3 Strength).
/// Phase 2 (HP &lt;= 50%, once): summons 2 Wretched Pests and upgrades Whip Lash to 3 hits.
/// </summary>
public sealed class Megaera : FuryBossBase
{
    private bool _inPhaseTwo;

    public override string? CustomVisualPath => "megaera.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 245, 230);

    public override int MaxInitialHp => MinInitialHp;

    private int WhipLashDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 7, 6);

    private int WhipLashHits => _inPhaseTwo ? 3 : 2;

    private int HellfireDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 16, 14);

    private int GlareStrength => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 4, 3);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Magic;

    private bool ShouldEnterPhaseTwo => !_inPhaseTwo && base.Creature.CurrentHp <= base.Creature.MaxHp / 2;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState whipLash1 = new("WHIP_LASH", WhipLashMove, new MultiAttackIntent(WhipLashDamage, () => WhipLashHits));
        MoveState hellfire = new("HELLFIRE", HellfireMove, new SingleAttackIntent(HellfireDamage), new StatusIntent(1));
        MoveState whipLash2 = new("WHIP_LASH_2", WhipLashMove, new MultiAttackIntent(WhipLashDamage, () => WhipLashHits));
        MoveState glare = new("GLARE", GlareMove, new BuffIntent());
        MoveState phaseTwoSummon = new("PHASE_TWO_SUMMON", PhaseTwoSummonMove, new SummonIntent());

        ConditionalBranchState afterLash1 = CreatePhaseBranch("AFTER_LASH_1", phaseTwoSummon, hellfire);
        ConditionalBranchState afterHellfire = CreatePhaseBranch("AFTER_HELLFIRE", phaseTwoSummon, whipLash2);
        ConditionalBranchState afterLash2 = CreatePhaseBranch("AFTER_LASH_2", phaseTwoSummon, glare);
        ConditionalBranchState afterGlare = CreatePhaseBranch("AFTER_GLARE", phaseTwoSummon, whipLash1);

        whipLash1.FollowUpState = afterLash1;
        hellfire.FollowUpState = afterHellfire;
        whipLash2.FollowUpState = afterLash2;
        glare.FollowUpState = afterGlare;
        phaseTwoSummon.FollowUpState = whipLash1;

        return new MonsterMoveStateMachine(
            [whipLash1, hellfire, whipLash2, glare, phaseTwoSummon, afterLash1, afterHellfire, afterLash2, afterGlare],
            whipLash1);
    }

    private ConditionalBranchState CreatePhaseBranch(string id, MoveState phaseTwoMove, MoveState normalNext)
    {
        ConditionalBranchState branch = new(id);
        branch.AddState(phaseTwoMove, () => ShouldEnterPhaseTwo);
        branch.AddState(normalNext, () => !ShouldEnterPhaseTwo);
        return branch;
    }

    private async Task WhipLashMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(WhipLashDamage)
            .WithHitCount(WhipLashHits)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task HellfireMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(HellfireDamage)
            .FromMonster(this)
            .Execute(null);
        await CardPileCmd.AddToCombatAndPreview<Burn>(targets, PileType.Discard, 1, null);
    }

    private async Task GlareMove(IReadOnlyList<Creature> targets)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.glare");
        TalkCmd.Play(line, base.Creature, VfxColor.Purple);
        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), base.Creature, GlareStrength, base.Creature, null);
    }

    private async Task PhaseTwoSummonMove(IReadOnlyList<Creature> targets)
    {
        _inPhaseTwo = true;
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.phase_two");
        TalkCmd.Play(line, base.Creature, VfxColor.Purple);

        string? slot1 = base.CombatState.Encounter?.GetNextSlot(base.CombatState);
        await CreatureCmd.Add<WretchedPest>(base.CombatState, slot1);

        string? slot2 = base.CombatState.Encounter?.GetNextSlot(base.CombatState);
        await CreatureCmd.Add<WretchedPest>(base.CombatState, slot2);
    }
}
