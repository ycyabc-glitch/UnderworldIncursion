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
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Tartarus;

/// <summary>
/// Tartarus shadow assassin. Alternates between gaining Lurk (halves next attack hit)
/// and striking from the shadows with Weak.
/// </summary>
public sealed class WretchedSneak : CustomMonsterModel
{
    public override string? CustomVisualPath => "wretched_sneak.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 29, 26);

    public override int MaxInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 33, 30);

    private int BackstabDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 13, 11);

    private int WeakStacks => 1;

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Magic;

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState hide = new("HIDE", HideMove, new BuffIntent());
        MoveState backstab = new("BACKSTAB", BackstabMove, new SingleAttackIntent(BackstabDamage), new DebuffIntent());

        hide.FollowUpState = backstab;
        backstab.FollowUpState = hide;

        return new MonsterMoveStateMachine([hide, backstab], hide);
    }

    private async Task HideMove(IReadOnlyList<Creature> targets)
    {
        await PowerCmd.Apply<LurkPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
    }

    private async Task BackstabMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(BackstabDamage)
            .FromMonster(this)
            .Execute(null);
        await PowerCmd.Apply<WeakPower>(new ThrowingPlayerChoiceContext(), targets, WeakStacks, base.Creature, null);
    }
}
