using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace UnderworldIncursion.Code.Relics;

/// <summary>
/// Granted by Eurydice's Refreshing Nectar option.
/// For the next 3 combats, gain +1 Energy and draw +1 card on Turn 1.
/// </summary>
public sealed class GoldenLeafAroma : UnderworldRelic
{
    public const int TotalCombats = 3;

    private int _remainingCombats = TotalCombats;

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
            if (base.DynamicVars.ContainsKey("Combats"))
            {
                base.DynamicVars["Combats"].BaseValue = _remainingCombats;
            }
            base.Status = _remainingCombats > 0 ? RelicStatus.Normal : RelicStatus.Disabled;
            InvokeDisplayAmountChanged();
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Combats", TotalCombats)
    ];

    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        if (_remainingCombats <= 0 || player != base.Owner)
        {
            return count;
        }

        if (player.Creature.CombatState?.RoundNumber == 1)
        {
            Flash();
            return count + 1m;
        }

        return count;
    }

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (_remainingCombats <= 0 || player != base.Owner)
        {
            return;
        }

        if (player.Creature.CombatState?.RoundNumber == 1)
        {
            Flash();
            await PlayerCmd.GainEnergy(1m, player);
        }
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
