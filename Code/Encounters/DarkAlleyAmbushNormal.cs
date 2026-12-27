using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Tartarus;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Act 1 Normal encounter: 2 Wretched Sneaks ambushing from the shadows.
/// </summary>
public sealed class DarkAlleyAmbushNormal() : CustomEncounterModel(RoomType.Monster)
{
    public override bool HasScene => true;

    public override IReadOnlyList<string> Slots => ["sneak0", "sneak1"];

    protected override string ScenePath => "dark_alley_ambush.tscn".EncounterScenePath();

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<WretchedSneak>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return
        [
            (ModelDb.Monster<WretchedSneak>().ToMutable(), "sneak0"),
            (ModelDb.Monster<WretchedSneak>().ToMutable(), "sneak1")
        ];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Overgrowth or Underdocks;
    }
}
