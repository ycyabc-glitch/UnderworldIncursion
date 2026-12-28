using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Elysium;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Act 3 Weak encounter: 3 self-destructing Flamewheels.
/// </summary>
public sealed class FlamewheelSwarmWeak() : CustomEncounterModel(RoomType.Monster)
{
    public override bool IsWeak => true;

    public override bool HasScene => true;

    public override IReadOnlyList<string> Slots => ["slot0", "slot1", "slot2"];

    protected override string ScenePath => "elysium_trio.tscn".EncounterScenePath();

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<Flamewheel>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return
        [
            (ModelDb.Monster<Flamewheel>().ToMutable(), "slot0"),
            (ModelDb.Monster<Flamewheel>().ToMutable(), "slot1"),
            (ModelDb.Monster<Flamewheel>().ToMutable(), "slot2")
        ];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Glory;
    }
}
