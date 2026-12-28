using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace UnderworldIncursion.Code.Relics;

/// <summary>
/// Granted alongside an upgraded Rare Attack by Patroclus's Spear of Achilles option.
/// Grants +2 Strength at the start of your next combat, then disables.
/// </summary>
public sealed class SpearOfAchilles : UnderworldRelic
{
    public const int StrengthBonus = 2;

    private int _remainingCombats = 1;

    public override bool ShowCounter => _remainingCombats > 0;

    public override int DisplayAmount => _remainingCombats;

    [SavedProperty]
    public int RemainingCombats
    {
        get => _remainingCombats;
        set
        {
            AssertMutable();
            _remainingCombats = Math.Max(0, value);
            base.Status = _remainingCombats > 0 ? RelicStatus.Normal : RelicStatus.Disabled;
            InvokeDisplayAmountChanged();
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Strength", StrengthBonus)
    ];

    public override async Task BeforeCombatStart()
    {
        if (_remainingCombats <= 0)
        {
            return;
        }

        Flash();
        await PowerCmd.Apply<StrengthPower>(
            new ThrowingPlayerChoiceContext(),
            base.Owner.Creature,
            base.DynamicVars["Strength"].BaseValue,
            base.Owner.Creature,
            null);
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        if (_remainingCombats > 0)
        {
            RemainingCombats--;
        }

        return Task.CompletedTask;
    }
}
