using System.Collections.Generic;
using System.Linq;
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

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Lord Hades Phase 2 Green Stygian Urn.
/// Heals Lord Hades for 20 HP and grants +2 Strength each turn it survives;
/// shattering it splashes 8 damage to players via UrnExplosionPower.
/// </summary>
public sealed class StygianUrn : CustomMonsterModel
{
    public const int HealAmount = 20;
    public const int StrengthGrant = 2;

    public override string? CustomVisualPath => "stygian_urn.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 26, 22);

    public override int MaxInitialHp => MinInitialHp;

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Stone;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        PlayerChoiceContext ctx = new ThrowingPlayerChoiceContext();
        await PowerCmd.Apply<MinionPower>(ctx, base.Creature, 1m, base.Creature, null);
        await PowerCmd.Apply<UrnExplosionPower>(ctx, base.Creature, 1m, base.Creature, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState soulSiphon = new("SOUL_SIPHON", SoulSiphonMove, new HealIntent(), new BuffIntent());
        soulSiphon.FollowUpState = soulSiphon;
        return new MonsterMoveStateMachine([soulSiphon], soulSiphon);
    }

    private async Task SoulSiphonMove(IReadOnlyList<Creature> targets)
    {
        Creature? hades = base.CombatState.Enemies.FirstOrDefault(e => e.IsAlive && e.Monster is LordHades);
        if (hades != null)
        {
            await CreatureCmd.Heal(hades, HealAmount);
            await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), hades, StrengthGrant, base.Creature, null);
        }
    }
}
