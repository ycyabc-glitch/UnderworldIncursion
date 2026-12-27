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

namespace UnderworldIncursion.Code.Monsters.Tartarus;

/// <summary>
/// Small Tartarus minion summoned by Megaera in Phase 2.
/// </summary>
public sealed class WretchedPest : CustomMonsterModel
{
    public override string? CustomVisualPath => "wretched_pest.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 16, 14);

    public override int MaxInitialHp => MinInitialHp;

    private int NibbleDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 5, 4);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Slime;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<MinionPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState nibble = new("NIBBLE", NibbleMove, new SingleAttackIntent(NibbleDamage));
        nibble.FollowUpState = nibble;
        return new MonsterMoveStateMachine([nibble], nibble);
    }

    private async Task NibbleMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(NibbleDamage)
            .FromMonster(this)
            .Execute(null);
    }
}
