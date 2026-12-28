using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Abstracts;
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

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Lord Hades Phase 1 summoned skull bomb.
/// Ticks for 1 turn, then explodes on Turn 2 for 18/21 damage and destroys itself.
/// </summary>
public sealed class HadesSkullBomb : CustomMonsterModel
{
    public override string? CustomVisualPath => "hades_skull_bomb.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 28, 24);

    public override int MaxInitialHp => MinInitialHp;

    private int ExplosionDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 21, 18);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Stone;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<MinionPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState ticking = new("TICKING", TickingMove, new BuffIntent());
        MoveState detonate = new("DETONATE", DetonateMove, new SingleAttackIntent(ExplosionDamage));

        ticking.FollowUpState = detonate;
        detonate.FollowUpState = detonate;

        return new MonsterMoveStateMachine([ticking, detonate], ticking);
    }

    private Task TickingMove(IReadOnlyList<Creature> targets)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.tick");
        TalkCmd.Play(line, base.Creature, VfxColor.Red);
        return Task.CompletedTask;
    }

    private async Task DetonateMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(ExplosionDamage)
            .FromMonster(this)
            .Execute(null);

        if (base.Creature.IsAlive)
        {
            await CreatureCmd.Kill(base.Creature, force: true);
        }
    }
}
