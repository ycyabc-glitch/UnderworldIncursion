using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using UnderworldIncursion.Code.Cards;
using UnderworldIncursion.Code.Extensions;

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Hydra Head (Magma): attacks for 9/10 and shuffles 1 Magma into the discard pile.
/// </summary>
public sealed class HydraMagmaHead : HydraHeadBase
{
    public override string? CustomVisualPath => "hydra_magma_head.tscn".MonsterScenePath();

    private int SpitDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 10, 9);

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState spitMagma = new("SPIT_MAGMA", SpitMagmaMove, new SingleAttackIntent(SpitDamage), new StatusIntent(1));
        spitMagma.FollowUpState = spitMagma;
        return new MonsterMoveStateMachine([spitMagma], spitMagma);
    }

    private async Task SpitMagmaMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SpitDamage)
            .FromMonster(this)
            .Execute(null);
        await CardPileCmd.AddToCombatAndPreview<Magma>(targets, PileType.Discard, 1, null);
    }
}
