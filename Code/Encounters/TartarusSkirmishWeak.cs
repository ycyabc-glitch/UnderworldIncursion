using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Tartarus;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Act 1 Weak encounter: a pack of 3 Numbskulls rushing out of Tartarus.
/// </summary>
public sealed class TartarusSkirmishWeak() : CustomEncounterModel(RoomType.Monster)
{
    public override bool IsWeak => true;

    public override bool HasScene => true;

    public override IReadOnlyList<string> Slots => ["skull0", "skull1", "skull2"];

    protected override string ScenePath => "tartarus_skirmish.tscn".EncounterScenePath();

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<Numbskull>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return
        [
            (ModelDb.Monster<Numbskull>().ToMutable(), "skull0"),
            (ModelDb.Monster<Numbskull>().ToMutable(), "skull1"),
            (ModelDb.Monster<Numbskull>().ToMutable(), "skull2")
        ];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Overgrowth or Underdocks;
    }
}
