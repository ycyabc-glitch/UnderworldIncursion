using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Elysium;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Act 3 Normal encounter: 1 Greatshield Exalted + 1 Brightbow Exalted (both respawn via SoulOrb).
/// </summary>
public sealed class ExaltedPhalanxNormal() : CustomEncounterModel(RoomType.Monster)
{
    public override bool HasScene => true;

    public override IReadOnlyList<string> Slots => ["left", "right"];

    protected override string ScenePath => "elysium_duo.tscn".EncounterScenePath();

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<GreatshieldExalted>(),
        ModelDb.Monster<BrightbowExalted>(),
        ModelDb.Monster<SoulOrb>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return
        [
            (ModelDb.Monster<GreatshieldExalted>().ToMutable(), "left"),
            (ModelDb.Monster<BrightbowExalted>().ToMutable(), "right")
        ];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Glory;
    }
}
