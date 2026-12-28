using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Bosses;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Ultimate Act 3 (Glory) Boss Encounter: Lord Hades ([REDACTED]).
/// </summary>
public sealed class HadesBoss() : CustomEncounterModel(RoomType.Boss)
{
    public override string? CustomRunHistoryIconPath => "hades_boss.png".UiPath();

    public override string? CustomRunHistoryIconOutlinePath => "hades_boss_outline.png".UiPath();

    public override string BossNodePath => "hades_boss_icon".UiPath();

    public override MegaSkeletonDataResource? BossNodeSpineResource => null;

    public override bool HasScene => true;

    public override IReadOnlyList<string> Slots => ["boss", "minion0", "minion1", "minion2"];

    protected override string ScenePath => "hades_boss.tscn".EncounterScenePath();

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<LordHades>(),
        ModelDb.Monster<HadesSkullBomb>(),
        ModelDb.Monster<StygianUrn>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return [(ModelDb.Monster<LordHades>().ToMutable(), "boss")];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Glory;
    }
}
