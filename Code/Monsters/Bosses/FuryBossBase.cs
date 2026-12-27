using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Runs;
using UnderworldIncursion.Code.Config;
using UnderworldIncursion.Code.Powers;

namespace UnderworldIncursion.Code.Monsters.Bosses;

/// <summary>
/// Shared base class for the three Fury sisters (Megaera, Alecto, Tisiphone).
/// Applies Extreme Measures at maximum Ascension (or when enabled in Mod Config).
/// </summary>
public abstract class FuryBossBase : CustomMonsterModel
{
    protected static bool IsExtremeMeasuresEnabled =>
        UnderworldConfig.AlwaysExtremeMeasures || RunManager.Instance.HasAscension(AscensionLevel.DoubleBoss);

    public override async Task AfterAddedToRoom()
    {
        await base.AfterAddedToRoom();
        if (IsExtremeMeasuresEnabled)
        {
            await PowerCmd.Apply<ExtremeMeasuresPower>(
                new ThrowingPlayerChoiceContext(),
                base.Creature,
                1m,
                base.Creature,
                null);
        }
    }

    /// <summary>
    /// Refreshes displayed enemy intents immediately during live combat (e.g. when Murderer's Mark is cleansed).
    /// </summary>
    public void RefreshIntentsNow()
    {
        NCreature? creatureNode = NCombatRoom.Instance?.GetCreatureNode(base.Creature);
        if (creatureNode != null && base.CombatState.IsLiveCombat())
        {
            TaskHelper.RunSafely(creatureNode.RefreshIntents());
        }
    }
}
