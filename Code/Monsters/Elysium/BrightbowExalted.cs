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
using MegaCrit.Sts2.Core.ValueProps;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Elysium;

/// <summary>
/// Elysium Brightbow Exalted.
/// Has Exalted Soul (respawns via Soul Orb). Alternates locking on (+3 Strength + Block) with heavy sniper shots.
/// </summary>
public sealed class BrightbowExalted : CustomMonsterModel
{
    public override string? CustomVisualPath => "brightbow_exalted.tscn".MonsterScenePath();

    public override int MinInitialHp => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 86, 78);

    public override int MaxInitialHp => MinInitialHp;

    private int AimBlock => AscensionHelper.GetValueIfAscension(AscensionLevel.ToughEnemies, 10, 8);

    private int PiercingArrowDamage => AscensionHelper.GetValueIfAscension(AscensionLevel.DeadlyEnemies, 32, 28);

    public override DamageSfxType TakeDamageSfxType => DamageSfxType.Armor;

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        await PowerCmd.Apply<ExaltedSoulPower>(new ThrowingPlayerChoiceContext(), base.Creature, 1m, base.Creature, null);
    }

    protected override MonsterMoveStateMachine GenerateMoveStateMachine()
    {
        MoveState takeAim = new("TAKE_AIM", TakeAimMove, new BuffIntent(), new DefendIntent());
        MoveState piercingArrow = new("PIERCING_ARROW", PiercingArrowMove, new SingleAttackIntent(PiercingArrowDamage));

        takeAim.FollowUpState = piercingArrow;
        piercingArrow.FollowUpState = takeAim;

        return new MonsterMoveStateMachine([takeAim, piercingArrow], takeAim);
    }

    private async Task TakeAimMove(IReadOnlyList<Creature> targets)
    {
        LocString line = L10NMonsterLookup($"{Id.Entry}.banter.aim");
        TalkCmd.Play(line, base.Creature, VfxColor.Gold);

        await PowerCmd.Apply<StrengthPower>(new ThrowingPlayerChoiceContext(), base.Creature, 3m, base.Creature, null);
        await CreatureCmd.GainBlock(base.Creature, AimBlock, ValueProp.Move, null);
    }

    private async Task PiercingArrowMove(IReadOnlyList<Creature> targets)
    {
        await DamageCmd.Attack(PiercingArrowDamage)
            .FromMonster(this)
            .Execute(null);
    }
}
