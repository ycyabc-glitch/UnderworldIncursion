using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Config;

namespace UnderworldIncursion.Code.Patches;

/// <summary>
/// Optional pool filter for Act 1 when <see cref="UnderworldConfig.UnderworldOnlyAct1"/> is enabled.
/// Runs after BaseLib's AddActContent postfix so Underworld encounters are already present.
/// </summary>
[HarmonyPatch]
public static class UnderworldPoolPatch
{
    private static readonly Type[] SupportedActTypes =
    [
        typeof(Overgrowth),
        typeof(Underdocks),
        typeof(Hive),
        typeof(Glory)
    ];

    private static IEnumerable<MethodBase> TargetMethods()
    {
        foreach (Type actType in SupportedActTypes)
        {
            MethodInfo? method = actType.GetMethod(
                nameof(ActModel.GenerateAllEncounters),
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            if (method != null)
            {
                yield return method;
            }
        }
    }

    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    private static void FilterAct1Encounters(ref IEnumerable<EncounterModel> __result)
    {
        if (!UnderworldConfig.UnderworldOnlyMode)
        {
            return;
        }

        List<EncounterModel> all = __result.ToList();
        List<EncounterModel> underworld = all
            .Where(e => e.GetType().Namespace?.StartsWith("UnderworldIncursion.", StringComparison.Ordinal) == true)
            .ToList();

        // Safety check: only replace the pool if every required room bucket is populated.
        bool hasWeak = underworld.Any(e => e.RoomType == RoomType.Monster && e.IsWeak);
        bool hasNormal = underworld.Any(e => e.RoomType == RoomType.Monster && !e.IsWeak);
        bool hasElite = underworld.Any(e => e.RoomType == RoomType.Elite);
        bool hasBoss = underworld.Any(e => e.RoomType == RoomType.Boss);

        if (hasWeak && hasNormal && hasElite && hasBoss)
        {
            __result = underworld;
        }
        else
        {
            MainFile.Logger.Warn("UnderworldOnlyMode skipped: missing one or more required encounter room types.");
            __result = all;
        }
    }
}
