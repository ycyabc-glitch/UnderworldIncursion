using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Bosses;
using UnderworldIncursion.Code.Monsters.Elysium;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Act 3 (Glory) Boss Encounter: Champions of Elysium — Theseus &amp; Asterius.
/// </summary>
public sealed class TheseusAndAsteriusBoss() : CustomEncounterModel(RoomType.Boss)
{
    public override string? CustomRunHistoryIconPath => "champions_boss.png".UiPath();

    public override string? CustomRunHistoryIconOutlinePath => "champions_boss_outline.png".UiPath();

    public override string BossNodePath => "champions_boss_icon".UiPath();

    public override MegaSkeletonDataResource? BossNodeSpineResource => null;

    public override bool HasScene => true;

    public override IReadOnlyList<string> Slots => ["asterius", "theseus"];

    protected override string ScenePath => "theseus_and_asterius_boss.tscn".EncounterScenePath();

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<Asterius>(),
        ModelDb.Monster<Theseus>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        Asterius asterius = (Asterius)ModelDb.Monster<Asterius>().ToMutable();
        asterius.IsBossVariant = true;

        return
        [
            (asterius, "asterius"),
            (ModelDb.Monster<Theseus>().ToMutable(), "theseus")
        ];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Glory;
    }
}
