using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using UnderworldIncursion.Code.Monsters.Bosses;
using UnderworldIncursion.Code.Monsters.Elysium;

namespace UnderworldIncursion.Code.Powers;

/// <summary>
/// Shared duo-boss passive for Theseus &amp; Asterius.
/// When one champion falls, the survivor heals 30 HP, cleanses all Debuffs, and gains +4 Strength!
/// </summary>
public sealed class ChampionsFuryPower : UnderworldPower
{
    public const int EnrageHeal = 30;
    public const int EnrageStrength = 4;

    private sealed class Data
    {
        public bool Triggered;
    }

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new HealVar(EnrageHeal),
        new DynamicVar("Strength", EnrageStrength)
    ];

    public override async Task AfterDeath(
        PlayerChoiceContext choiceContext,
        Creature creature,
        CardModel? source,
        bool wasRemovalPrevented,
        float deathAnimLength)
    {
        if (creature == base.Owner || !base.Owner.IsAlive)
        {
            return;
        }

        bool isPartner = creature.Monster is Theseus or Asterius;
        if (!isPartner)
        {
            return;
        }

        Data data = GetInternalData<Data>();
        if (data.Triggered)
        {
            return;
        }

        data.Triggered = true;
        Flash();

        string banterKey = base.Owner.Monster is Theseus
            ? $"{Id.Entry}.banter.theseus"
            : $"{Id.Entry}.banter.asterius";
        TalkCmd.Play(new LocString("powers", banterKey), base.Owner, VfxColor.Gold);

        await CreatureCmd.Heal(base.Owner, EnrageHeal);

        List<PowerModel> debuffs = base.Owner.Powers
            .Where(p => p.Type == PowerType.Debuff)
            .ToList();
        foreach (PowerModel debuff in debuffs)
        {
            await PowerCmd.Remove(debuff);
        }

        await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner, EnrageStrength, base.Owner, null);
    }
}
