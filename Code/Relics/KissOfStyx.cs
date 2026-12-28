using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace UnderworldIncursion.Code.Relics;

/// <summary>
/// Granted by Patroclus in Act 3 (Elysium).
/// Prevents fatal damage once and heals 30% of Max HP (Death Defiance!).
/// </summary>
public sealed class KissOfStyx : UnderworldRelic
{
    public const int RevivePercent = 30;

    private bool _wasUsed;

    public override bool IsUsedUp => _wasUsed;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new HealVar(RevivePercent)
    ];

    [SavedProperty]
    public bool WasUsed
    {
        get => _wasUsed;
        set
        {
            AssertMutable();
            _wasUsed = value;
            if (IsUsedUp)
            {
                base.Status = RelicStatus.Disabled;
            }
        }
    }

    public override bool ShouldDieLate(Creature creature)
    {
        if (creature != base.Owner.Creature || WasUsed)
        {
            return true;
        }

        return false;
    }

    public override async Task AfterPreventingDeath(Creature creature)
    {
        Flash();
        WasUsed = true;
        decimal healAmount = Math.Max(1m, Math.Round(creature.MaxHp * (base.DynamicVars.Heal.BaseValue / 100m)));
        await CreatureCmd.Heal(creature, healAmount);
    }
}
