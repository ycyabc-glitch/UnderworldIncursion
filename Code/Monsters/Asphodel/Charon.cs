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
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.MonsterMoves.MonsterMoveStateMachine;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Asphodel;

/// <summary>
/// Charon, Stygian Boatman — Secret event Elite triggered by stealing from Charon's Stash.
/// Dynamically scales HP and attack values with the current Act (Acts 1 / 2 / 3+),
/// and gains bonus Strength from the player's Gold hoard via Ferryman's Toll.
/// </summary>
public sealed class Charon : CustomMonsterModel
{
    public override string? CustomVisualPath => "charon.tscn".MonsterScenePath();

    private int CurrentActIndex =>
        base.CombatState?.RunState.CurrentActIndex
        ?? RunManager.Instance.DebugOnlyGetState()?.CurrentActIndex
        ?? 0;

    public override int MinInitialHp
    {
        get
        {
            int baseHp = CurrentActIndex switch
            {
                <= 0 => 115,
                1 => 195,
                _ => 290
            };
            return AscensionHelper.GetValueIfAscension(
                AscensionLevel.ToughEnemies,
                (int)Math.Round(baseHp * 1.15),
                baseHp);
        }
    }

    public override int MaxInitialHp => MinInitialHp;

    private int OarSweepDamage => CurrentActIndex switch
    {
        <= 0 => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 20, 18),
        1 => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 29, 26),
        _ => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 38, 34)
    };

    private int StygianTideDamage => CurrentActIndex switch
    {
        <= 0 => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 9, 8),
        1 => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 12, 11),
        _ => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 16, 14)
    };

    private int SoulFlameDamage => CurrentActIndex switch
    {
        <= 0 => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 16, 14),
        1 => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 22, 20),
        _ => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 29, 26)
    };

    private int SoulFlameBlock => CurrentActIndex switch
    {
        <= 0 => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 18, 15),
        1 => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 24, 20),
        _ => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 30, 25)
    };

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Magic;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();

        LocString intro = L10NMonsterLookup($"{Id.Entry}.banter.intro");
        TalkCmd.Play(intro, base.Creature, VfxColor.Purple);

        int highestGold = base.CombatState.Players.Count > 0
            ? base.CombatState.Players.Max(p => p.Gold)
            : 0;

        int bonusStrength = Math.Min(
            FerrymansTollPower.MaxBonusStrength,
            highestGold / FerrymansTollPower.GoldPerStrength);

        if (bonusStrength > 0)
        {
            PlayerChoiceContext ctx = new ThrowingPlayerChoiceContext();
            await PowerCmd.Apply<FerrymansTollPower>(ctx, base.Creature, bonusStrength, base.Creature, null);
            await PowerCmd.Apply<StrengthPower>(ctx, base.Creature, bonusStrength, base.Creature, null);
        }
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState oarSweep = new("OAR_SWEEP", OarSweepMove, new SingleAttackIntent(OarSweepDamage));
        MoveState stygianTide = new("STYGIAN_TIDE", StygianTideMove, new MultiAttackIntent(StygianTideDamage, 2), new DebuffIntent());
        MoveState soulFlame = new("SOUL_FLAME", SoulFlameMove, new SingleAttackIntent(SoulFlameDamage), new DefendIntent());

        oarSweep.FollowUpState = stygianTide;
        stygianTide.FollowUpState = soulFlame;
        soulFlame.FollowUpState = oarSweep;

        return new MonsterMoveStateMachine([oarSweep, stygianTide, soulFlame], oarSweep);
    }

    private async Task OarSweepMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(OarSweepDamage)
            .FromMonster(this)
            .Execute(null);
    }

    private async Task StygianTideMove(IReadOnlyList<Creature> targets)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.tide");
        TalkCmd.Play(line, base.Creature, VfxColor.Purple);

        await DamageCmd.Attack(StygianTideDamage)
            .WithHitCount(2)
            .FromMonster(this)
            .Execute(null);
        await PowerCmd.Apply<WeakPower>(new ThrowingPlayerChoiceContext(), targets, 2m, base.Creature, null);
    }

    private async Task SoulFlameMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(SoulFlameDamage)
            .FromMonster(this)
            .Execute(null);
        await CreatureCmd.GainBlock(base.Creature, SoulFlameBlock, ValueProp.Move, null);
    }
}
