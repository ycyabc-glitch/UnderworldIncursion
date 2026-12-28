using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Asphodel;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Act 2 Normal encounter: 2 Dracons.
/// </summary>
public sealed class TwinDraconsNormal() : CustomEncounterModel(RoomType.Monster)
{
    public override bool HasScene => true;

    public override IReadOnlyList<string> Slots => ["left", "right"];

    protected override string ScenePath => "asphodel_duo.tscn".EncounterScenePath();

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<Dracon>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return
        [
            (ModelDb.Monster<Dracon>().ToMutable(), "left"),
            (ModelDb.Monster<Dracon>().ToMutable(), "right")
        ];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Hive;
    }
}
