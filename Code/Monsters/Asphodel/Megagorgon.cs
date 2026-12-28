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
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Asphodel;

/// <summary>
/// Act 2 Elite duo partner (with Skull-Crusher).
/// Starts with persistent Underworld Armor; petrifies with Dazed + Weak and fortifies allies.
/// </summary>
public sealed class Megagorgon : CustomMonsterModel
{
    public override string? CustomVisualPath => "megagorgon.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 100, 92);

    public override int MaxInitialHp => MinInitialHp;

    private int StartingArmor => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 30, 25);

    private int GazeDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 14, 12);

    private int BarrageDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 6, 5);

    private int FortifyBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 15, 12);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Stone;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<UnderworldArmorPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
        await CreatureCmd.GainBlock(base.Creature, StartingArmor, ValueProp.Unpowered, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState petrifyingGaze = new(
            "PETRIFYING_GAZE",
            PetrifyingGazeMove,
            new SingleAttackIntent(GazeDamage),
            new StatusIntent(2),
            new DebuffIntent());
        MoveState serpentBarrage = new("SERPENT_BARRAGE", SerpentBarrageMove, new MultiAttackIntent(BarrageDamage, 3));
        MoveState fortifyShell = new("FORTIFY_SHELL", FortifyShellMove, new DefendIntent());

        petrifyingGaze.FollowUpState = serpentBarrage;
        serpentBarrage.FollowUpState = fortifyShell;
        fortifyShell.FollowUpState = petrifyingGaze;

        return new MonsterMoveStateMachine([petrifyingGaze, serpentBarrage, fortifyShell], petrifyingGaze);
    }

    private async Task PetrifyingGazeMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(GazeDamage)
            .FromMonster(this)
            .Execute(null);
        await CardPileCmd.AddToCombatAndPreview<Dazed>(targets, PileType.Draw, 2, null, CardPilePosition.Random);
        await PowerCmd.Apply<WeakPower>(new ThrowingPlayerChoiceContext(), targets, 1m, base.Creature, null);
    }

    private async Task SerpentBarrageMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(BarrageDamage)
            .WithHitCount(3)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task FortifyShellMove(IReadOnlyList<Creature> targets)
    {
        foreach (Creature ally in base.CombatState.Enemies.Where(e => e.IsAlive))
        {
            await CreatureCmd.GainBlock(ally, FortifyBlock, ValueProp.Move, null);
        }
    }
}
