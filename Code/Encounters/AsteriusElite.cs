using System.Collections.Generic;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Monsters.Elysium;

namespace UnderworldIncursion.Code.Encounters;

/// <summary>
/// Act 3 (Glory) Elite encounter: solo duel with Asterius, the Bull of Minos.
/// Winning here causes Asterius to start the Theseus &amp; Asterius Boss fight at 80% HP!
/// </summary>
public sealed class AsteriusElite() : CustomEncounterModel(RoomType.Elite)
{
    public override IEnumerable<MonsterModel> AllPossibleMonsters =>
    [
        ModelDb.Monster<Asterius>()
    ];

    protected override IReadOnlyList<(MonsterModel, string?)> GenerateMonsters()
    {
        Asterius asterius = (Asterius)ModelDb.Monster<Asterius>().ToMutable();
        asterius.IsBossVariant = false;
        return [(asterius, null)];
    }

    public override bool IsValidForAct(ActModel act)
    {
        return act is Glory;
    }
}
