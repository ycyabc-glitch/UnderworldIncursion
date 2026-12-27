using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Monsters.Tartarus;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Act 1 Elite encounter: Armored Wretched Thug.
/// </summary>
public sealed class ArmoredThugElite() : CustomEncounterModel(RoomType.Elite)
{
    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<ArmoredThug>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return
        [
            (ModelDb.Monster<ArmoredThug>().ToMutable(), null)
        ];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Overgrowth or Underdocks;
    }
}
