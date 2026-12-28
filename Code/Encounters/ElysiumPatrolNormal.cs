using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Elysium;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Act 3 Normal encounter: 2 Brightbow Exalted + 1 Flamewheel.
/// </summary>
public sealed class ElysiumPatrolNormal() : CustomEncounterModel(RoomType.Monster)
{
    public override bool HasScene => true;

    public override IReadOnlyList<string> Slots => ["slot0", "slot1", "slot2"];

    protected override string ScenePath => "elysium_trio.tscn".EncounterScenePath();

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<BrightbowExalted>(),
        ModelDb.Monster<Flamewheel>(),
        ModelDb.Monster<SoulOrb>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return
        [
            (ModelDb.Monster<Flamewheel>().ToMutable(), "slot0"),
            (ModelDb.Monster<BrightbowExalted>().ToMutable(), "slot1"),
            (ModelDb.Monster<BrightbowExalted>().ToMutable(), "slot2")
        ];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Glory;
    }
}
