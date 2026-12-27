using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Tartarus;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Act 1 Normal encounter: 1 Wretched Thug flanked by 2 Numbskulls.
/// </summary>
public sealed class TartarusPatrolNormal() : CustomEncounterModel(RoomType.Monster)
{
    public override bool HasScene => true;

    public override IReadOnlyList<string> Slots => ["skull0", "thug", "skull1"];

    protected override string ScenePath => "tartarus_patrol.tscn".EncounterScenePath();

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<WretchedThug>(),
        ModelDb.Monster<Numbskull>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return
        [
            (ModelDb.Monster<Numbskull>().ToMutable(), "skull0"),
            (ModelDb.Monster<WretchedThug>().ToMutable(), "thug"),
            (ModelDb.Monster<Numbskull>().ToMutable(), "skull1")
        ];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Overgrowth or Underdocks;
    }
}
