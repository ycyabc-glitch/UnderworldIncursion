using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using UnderworldIncursion.Code.Extensions;

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Hydra Head (Venom): attacks for 7/8 and applies 1 Weak and 1 Vulnerable.
/// </summary>
public sealed class HydraVenomHead : HydraHeadBase
{
    public override string? CustomVisualPath => "hydra_venom_head.tscn".MonsterScenePath();

    private int VenomDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 8, 7);

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState venomSpit = new("VENOM_SPIT", VenomSpitMove, new SingleAttackIntent(VenomDamage), new DebuffIntent());
        venomSpit.FollowUpState = venomSpit;
        return new MonsterMoveStateMachine([venomSpit], venomSpit);
    }

    private async Task VenomSpitMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(VenomDamage)
            .FromMonster(this)
            .Execute(null);
        PlayerChoiceContext ctx = new ThrowingPlayerChoiceContext();
        await PowerCmd.Apply<WeakPower>(ctx, targets, 1m, base.Creature, null);
        await PowerCmd.Apply<VulnerablePower>(ctx, targets, 1m, base.Creature, null);
    }
}
