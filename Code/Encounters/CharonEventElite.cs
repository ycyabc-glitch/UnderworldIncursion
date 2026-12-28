using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Monsters.Asphodel;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Secret event-only Elite fight against Charon, triggered exclusively from Charon's Stash.
/// Returns false for IsValidForAct so it never spawns on normal map Elite nodes.
/// </summary>
public sealed class CharonEventElite() : CustomEncounterModel(RoomType.Elite)
{
    // The player already took 150 Gold before the fight; Charon's Loyalty Card is added via event extraRewards.
    public override int MinGoldReward => 0;

    public override int MaxGoldReward => 0;

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<Charon>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return
        [
            (ModelDb.Monster<Charon>().ToMutable(), null)
        ];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return false;
    }
}
