namespace UnderworldIncursion.Code.Modifiers;

/// <summary>
/// Pact of Punishment — Extreme Measures (+2 Heat).
/// Activates Extreme Measures upgrades on all Underworld Bosses
/// (Furies phantom sisters, Bone Hydra 4th head, Theseus Macedonian Chariot, Hades EM4 Phase 3).
/// </summary>
public sealed class ExtremeMeasuresModifier : UnderworldModifier
{
    public override int SortOrder => 10;
}
