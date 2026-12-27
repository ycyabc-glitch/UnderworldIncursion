using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Audio;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Tisiphone — Fury of Murder.
/// Marks the player with Murderer's Mark (escalating turn-end damage, cleansed by dealing 20+ damage to her in 1 turn).
/// Execution deals double damage if the target is still Marked!
/// </summary>
public sealed class Tisiphone : FuryBossBase
{
    public override string? CustomVisualPath => "tisiphone.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 255, 240);

    public override int MaxInitialHp => MinInitialHp;

    private int InitialMarkAmount => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 4, 3);

    private int HuntDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 10, 9);

    private int BaseExecutionDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 18, 16);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Flesh;

    private bool HasAnyMarkedPlayer()
    {
        return base.CombatState?.Players.Any(p => p.Creature.IsAlive && p.Creature.HasPower<MurderersMarkPower>()) == true;
    }

    private int GetExecutionDamage()
    {
        return HasAnyMarkedPlayer() ? BaseExecutionDamage * 2 : BaseExecutionDamage;
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState whisper = new("WHISPER", WhisperMove, new DebuffIntent(strong: true));
        MoveState hunt = new("HUNT", HuntMove, new MultiAttackIntent(HuntDamage, 2));
        MoveState execution = new("EXECUTION", ExecutionMove, new SingleAttackIntent(() => GetExecutionDamage()));

        whisper.FollowUpState = hunt;
        hunt.FollowUpState = execution;
        execution.FollowUpState = whisper;

        return new MonsterMoveStateMachine([whisper, hunt, execution], whisper);
    }

    private async Task WhisperMove(IReadOnlyList<Creature> targets)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.whisper");
        TalkCmd.Play(line, base.Creature, VfxColor.Cyan);

        PlayerChoiceContext choiceContext = new ThrowingPlayerChoiceContext();
        foreach (Creature target in targets)
        {
            if (!target.IsAlive)
            {
                continue;
            }

            int amountToAdd = target.HasPower<MurderersMarkPower>()
                ? MurderersMarkPower.TurnIncrement
                : InitialMarkAmount;

            await PowerCmd.Apply<MurderersMarkPower>(choiceContext, target, amountToAdd, base.Creature, null);
        }

        RefreshIntentsNow();
    }

    private async Task HuntMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(HuntDamage)
            .WithHitCount(2)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task ExecutionMove(IReadOnlyList<Creature> targets)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.execution");
        TalkCmd.Play(line, base.Creature, VfxColor.Red);

        await DamageCmd.Attack(GetExecutionDamage())
            .FromMonster(this)
            .Execute(null);
    }
}
