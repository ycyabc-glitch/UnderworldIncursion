using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Hades-inspired Armor: Block does not clear at the start of turn;
/// breaking all Block immediately Stuns this enemy for 1 turn.
/// </summary>
public sealed class UnderworldArmorPower : UnderworldPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Block),
        StunIntent.GetStaticHoverTip()
    ];

    public override bool ShouldClearBlock(Creature creature)
    {
        return base.Owner != creature;
    }

    public override async Task AfterBlockBroken(PlayerChoiceContext choiceContext, Creature target, Creature? breaker)
    {
        if (target != base.Owner || !base.Owner.IsAlive)
        {
            return;
        }

        Flash();
        await CreatureCmd.Stun(base.Owner);
    }
}
