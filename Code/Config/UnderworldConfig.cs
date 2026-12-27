using BaseLib.Config;

namespace UnderworldIncursion.Code.Config;

/// <summary>
/// Configuration exposed in the BaseLib Mod Settings menu.
/// </summary>
internal sealed class UnderworldConfig : SimpleModConfig
{
    /// <summary>
    /// When enabled, Act 1 (Overgrowth and Underdocks) only spawns encounters from Underworld Incursion.
    /// When disabled (default), Underworld encounters are mixed into the vanilla Act 1 pools.
    /// </summary>
    [ConfigHoverTip]
    public static bool UnderworldOnlyMode { get; set; } = false;

    /// <summary>
    /// When enabled, the Furies boss encounter always activates "Extreme Measures" (the other two sisters
    /// strike as phantoms on Rounds 3 and 6) regardless of Ascension level.
    /// When disabled (default), Extreme Measures activates at maximum Ascension (DoubleBoss / A10).
    /// </summary>
    [ConfigHoverTip]
    public static bool AlwaysExtremeMeasures { get; set; } = false;
}
