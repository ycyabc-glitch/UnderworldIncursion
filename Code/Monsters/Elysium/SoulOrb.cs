using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Audio;
using MegaCrit.Sts2.Core.Combat;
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
using UnderworldIncursion.Code.Extensions;

namespace UnderworldIncursion.Code.Monsters.Elysium;

public enum ExaltedSoulKind
{
    Greatshield,
    Brightbow
}

/// <summary>
/// Drifting Soul Orb left behind when an Elysium Exalted warrior dies.
/// If not shattered within 2 turns, reforms the original Exalted warrior at 60% HP with +2 Strength!
/// </summary>
public sealed class SoulOrb : CustomMonsterModel
{
    private ExaltedSoulKind _soulKind = ExaltedSoulKind.Greatshield;

    public override string? CustomVisualPath => "soul_orb.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 32, 28);

    public override int MaxInitialHp => MinInitialHp;

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Magic;

    public void Configure(ExaltedSoulKind kind)
    {
        _soulKind = kind;
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState reformWait = new("REFORM_WAIT", ReformWaitMove, new BuffIntent());
        MoveState reformComplete = new("REFORM_COMPLETE", ReformCompleteMove, new SummonIntent());

        reformWait.FollowUpState = reformComplete;
        reformComplete.FollowUpState = reformComplete;

        return new MonsterMoveStateMachine([reformWait, reformComplete], reformWait);
    }

    private Task ReformWaitMove(IReadOnlyList<Creature> targets)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.pulsing");
        TalkCmd.Play(line, base.Creature, VfxColor.Cyan);
        return Task.CompletedTask;
    }

    private async Task ReformCompleteMove(IReadOnlyList<Creature> targets)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.reborn");
        TalkCmd.Play(line, base.Creature, VfxColor.Gold);

        MonsterModel rebornModel = _soulKind == ExaltedSoulKind.Brightbow
            ? ModelDb.Monster<BrightbowExalted>().ToMutable()
            : ModelDb.Monster<GreatshieldExalted>().ToMutable();

        string? slot = base.Creature.SlotName;
        Creature reborn = await CreatureCmd.Add(rebornModel, base.CombatState, CombatSide.Enemy, slot);

        decimal sixtyPercent = Math.Max(1m, Math.Round(reborn.MaxHp * 0.60m));
        await CreatureCmd.SetCurrentHp(reborn, sixtyPercent);
        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), reborn, 2m, reborn, null);

        await CreatureCmd.Kill(base.Creature, force: true);
    }
}
