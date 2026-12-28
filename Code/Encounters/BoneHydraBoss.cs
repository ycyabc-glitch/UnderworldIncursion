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
/// Act 2 (Hive) Boss Encounter: Lernie, the Bone Hydra.
/// Includes 4 head slots for Phase 2 &amp; Phase 3 summons (4th slot used in Extreme Measures).
/// </summary>
public sealed class BoneHydraBoss() : CustomEncounterModel(RoomType.Boss)
{
    public override string? CustomRunHistoryIconPath => "bone_hydra_boss.png".UiPath();

    public override string? CustomRunHistoryIconOutlinePath => "bone_hydra_boss_outline.png".UiPath();

    public override string BossNodePath => "bone_hydra_boss_icon".UiPath();

    public override MegaSkeletonDataResource? BossNodeSpineResource => null;

    public override bool HasScene => true;

    public override IReadOnlyList<string> Slots => ["boss", "head0", "head1", "head2", "head3"];

    protected override string ScenePath => "bone_hydra_boss.tscn".EncounterScenePath();

    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<BoneHydra>(),
        ModelDb.Monster<HydraMagmaHead>(),
        ModelDb.Monster<HydraVenomHead>(),
        ModelDb.Monster<HydraSlammerHead>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        return [(ModelDb.Monster<BoneHydra>().ToMutable(), "boss")];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Hive;
    }
}
