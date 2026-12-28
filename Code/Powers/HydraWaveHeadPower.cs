using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Bone Hydra (Wave Variant): At the end of every even round, Lernie gains 12 Block.
/// </summary>
public sealed class HydraWaveHeadPower : UnderworldPower
{
    public const int WaveBlock = 12;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(WaveBlock, ValueProp.Unpowered)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Enemy || !participants.Contains(base.Owner) || !base.Owner.IsAlive)
        {
            return;
        }

        if (base.CombatState.RoundNumber % 2 == 0)
        {
            Flash();
            await CreatureCmd.GainBlock(base.Owner, base.DynamicVars.Block, null);
        }
    }
}
