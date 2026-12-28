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
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Elysium;

/// <summary>
/// Elysium Greatshield Exalted.
/// Has Exalted Soul (respawns via Soul Orb) and Phalanx (halves first attack hit each turn).
/// Cycle: Raise Shield (Self Block 24/28, allies Block 10/12) -> Shield Bash (24/27 + 1 Vulnerable) -> repeat.
/// </summary>
public sealed class GreatshieldExalted : CustomMonsterModel
{
    public override string? CustomVisualPath => "greatshield_exalted.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 105, 95);

    public override int MaxInitialHp => MinInitialHp;

    private int SelfBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 28, 24);

    private int AllyBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 12, 10);

    private int ShieldBashDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 27, 24);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.ArmorBig;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        PlayerChoiceContext ctx = new ThrowingPlayerChoiceContext();
        await PowerCmd.Apply<ExaltedSoulPower>(ctx, base.Creature, 1m, base.Creature, null);
        await PowerCmd.Apply<PhalanxPower>(ctx, base.Creature, 1m, base.Creature, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState raiseShield = new("RAISE_SHIELD", RaiseShieldMove, new DefendIntent());
        MoveState shieldBash = new("SHIELD_BASH", ShieldBashMove, new SingleAttackIntent(ShieldBashDamage), new DebuffIntent());

        raiseShield.FollowUpState = shieldBash;
        shieldBash.FollowUpState = raiseShield;

        return new MonsterMoveStateMachine([raiseShield, shieldBash], raiseShield);
    }

    private async Task RaiseShieldMove(IReadOnlyList<Creature> targets)
    {
        await CreatureCmd.GainBlock(base.Creature, SelfBlock, ValueProp.Move, null);
        foreach (Creature ally in base.CombatState.Enemies.Where(e => e.IsAlive && e != base.Creature))
        {
            await CreatureCmd.GainBlock(ally, AllyBlock, ValueProp.Move, null);
        }
    }

    private async Task ShieldBashMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(ShieldBashDamage)
            .FromMonster(this)
            .Execute(null);
        await PowerCmd.Apply<VulnerablePower>(new ThrowingPlayerChoiceContext(), targets, 1m, base.Creature, null);
    }
}
