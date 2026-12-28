using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Asphodel;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Act 2 Elite encounter: Megagorgon &amp; Skull-Crusher.
/// </summary>
public sealed class MegagorgonDuoElite() : CustomEncounterModel(RoomType.Elite)
{
    public override bool HasScene => true;

    public override IReadOnlyList<string> Slots => ["left", "right"];

    protected override string ScenePath => "asphodel_duo.tscn".EncounterScenePath();

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<Megagorgon>(),
        ModelDb.Monster<SkullCrusher>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return
        [
            (ModelDb.Monster<SkullCrusher>().ToMutable(), "left"),
            (ModelDb.Monster<Megagorgon>().ToMutable(), "right")
        ];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Hive;
    }
}
