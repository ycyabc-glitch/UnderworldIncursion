using System.Linq;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using UnderworldIncursion.Code.Config;
using UnderworldIncursion.Code.Modifiers;

namespace UnderworldIncursion.Code.Helpers;

/// <summary>
/// Central helper for checking active Pact of Punishment modifiers and Extreme Measures state.
/// </summary>
public static class PactHelper
{
    public static bool HasModifier<T>() where T : ModifierModel
    {
        RunState? state = RunManager.Instance.DebugOnlyGetState();
        return state?.Modifiers.Any(m => m is T) == true;
    }

    /// <summary>
    /// Returns true if Extreme Measures is active via Mod Config, max Ascension (DoubleBoss / A10),
    /// or the Extreme Measures Pact of Punishment run modifier.
    /// </summary>
    public static bool IsExtremeMeasuresActive()
    {
        return UnderworldConfig.AlwaysExtremeMeasures
               || RunManager.Instance.HasAscension(AscensionLevel.DoubleBoss)
               || HasModifier<ExtremeMeasuresModifier>();
    }
}
