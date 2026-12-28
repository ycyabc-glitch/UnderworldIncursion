using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using UnderworldIncursion.Code.Monsters.Elysium;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Elysium signature Exalted Soul mechanic.
/// When the Exalted soldier dies, it leaves behind a Soul Orb at the same slot.
/// If the Soul Orb is not destroyed within 2 turns, the Exalted warrior respawns at 60% HP with +2 Strength!
/// </summary>
public sealed class ExaltedSoulPower : UnderworldPower
{
    private sealed class Data
    {
        public bool OrbSpawned;
    }

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext,
        Creature creature,
        CardModel? source,
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (creature != base.Owner || wasRemovalPrevented)
        {
            return;
        }

        Data data = GetInternalData<Data>();
        if (data.OrbSpawned)
        {
            return;
        }

        ExaltedSoulKind kind = creature.Monster switch
        {
            GreatshieldExalted => ExaltedSoulKind.Greatshield,
            BrightbowExalted => ExaltedSoulKind.Brightbow,
            _ => ExaltedSoulKind.Greatshield
        };

        data.OrbSpawned = true;
        Flash();

        SoulOrb orb = (SoulOrb)ModelDb.Monster<SoulOrb>().ToMutable();
        orb.Configure(kind);
        await CreatureCmd.Add(orb, base.CombatState, CombatSide.Enemy, creature.SlotName);
    }
}
