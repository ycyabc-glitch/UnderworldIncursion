using BaseLib.Abstracts;
using BaseLib.Extensions;
using UnderworldIncursion.Code.Extensions;

namespace UnderworldIncursion.Code.Modifiers;

/// <summary>
/// Base class for Pact of Punishment custom run modifiers.
/// Registered automatically in Custom Run's Bad Modifiers list by BaseLib.
/// </summary>
public abstract class UnderworldModifier : CustomModifierModel
{
    public override ModifierAlignment Alignment => ModifierAlignment.Bad;

    protected override string IconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".ModifierImagePath();
}
