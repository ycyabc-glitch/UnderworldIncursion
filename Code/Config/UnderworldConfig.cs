using BaseLib.Config;

namespace UnderworldIncursion.Code.Config;

/// <summary>
/// Configuration exposed in the BaseLib Mod Settings menu.
/// </summary>
internal sealed class UnderworldConfig : SimpleModConfig
{
    /// <summary>
    /// When enabled, Acts 1–3 only spawn encounters from Underworld Incursion.
    /// When disabled (default), Underworld encounters are mixed into the vanilla pools.
    /// </summary>
    [ConfigHoverTip]
    public static bool UnderworldOnlyMode { get; set; } = false;

    /// <summary>
    /// When enabled, all Underworld Bosses always activate their Extreme Measures upgrades
    /// regardless of Ascension level or Pact of Punishment modifiers.
    /// </summary>
    [ConfigHoverTip]
    public static bool AlwaysExtremeMeasures { get; set; } = false;

    /// <summary>
    /// When enabled, the Act 3 (Glory) Boss is guaranteed to be Lord Hades ([REDACTED]).
    /// </summary>
    [ConfigHoverTip]
    public static bool GuaranteeLordHadesBoss { get; set; } = false;
}
