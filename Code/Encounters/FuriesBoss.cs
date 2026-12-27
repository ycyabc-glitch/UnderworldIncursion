using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Extensions;
using UnderworldIncursion.Code.Monsters.Bosses;
using UnderworldIncursion.Code.Monsters.Tartarus;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Act 1 Boss Encounter: The Furies.
/// Randomly picks one of the three Fury sisters (Megaera, Alecto, or Tisiphone) each run.
/// Includes minion slots for Megaera's Phase 2 Wretched Pest summons.
/// </summary>
public sealed class FuriesBoss() : CustomEncounterModel(RoomType.Boss)
{
    public override string? CustomRunHistoryIconPath => "furies_boss.png".UiPath();

    public override string? CustomRunHistoryIconOutlinePath => "furies_boss_outline.png".UiPath();

    public override string BossNodePath => "furies_boss_icon".UiPath();

    public override MegaSkeletonDataResource? BossNodeSpineResource => null;

    public override bool HasScene => true;

    public override IReadOnlyList<string> Slots => ["boss", "minion_top", "minion_bottom"];

    protected override string ScenePath => "furies_boss.tscn".EncounterScenePath();

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<Megaera>(),
        ModelDb.Monster<Alecto>(),
        ModelDb.Monster<Tisiphone>(),
        ModelDb.Monster<WretchedPest>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        MonsterModel sister = this.Rng.NextInt(3) switch
        {
            0 => ModelDb.Monster<Megaera>().ToMutable(),
            1 => ModelDb.Monster<Alecto>().ToMutable(),
            _ => ModelDb.Monster<Tisiphone>().ToMutable()
        };

        return [(sister, "boss")];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Overgrowth or Underdocks;
    }
}
