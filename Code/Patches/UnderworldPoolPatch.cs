using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Rooms;
using UnderworldIncursion.Code.Config;
using UnderworldIncursion.Code.Encounters;

namespace UnderworldIncursion.Code.Patches;

/// <summary>
/// Optional pool filters for Acts 1–3:
/// - <see cref="UnderworldConfig.UnderworldOnlyMode"/> replaces act pools with Underworld Incursion encounters.
/// - <see cref="UnderworldConfig.GuaranteeLordHadesBoss"/> guarantees Act 3 (Glory) culminates in Lord Hades.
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
    private static void FilterActEncounters(ActModel __instance, ref IEnumerable<EncounterModel> __result)
    {
        if (!UnderworldConfig.UnderworldOnlyMode && !UnderworldConfig.GuaranteeLordHadesBoss)
        {
            return;
        }

        List<EncounterModel> working = __result.ToList();

        if (UnderworldConfig.UnderworldOnlyMode)
        {
            List<EncounterModel> underworld = working
                .Where(e => e.GetType().Namespace?.StartsWith("UnderworldIncursion.", StringComparison.Ordinal) == true)
                .ToList();

            bool hasWeak = underworld.Any(e => e.RoomType == RoomType.Monster && e.IsWeak);
            bool hasNormal = underworld.Any(e => e.RoomType == RoomType.Monster && !e.IsWeak);
            bool hasElite = underworld.Any(e => e.RoomType == RoomType.Elite);
            bool hasBoss = underworld.Any(e => e.RoomType == RoomType.Boss);

            if (hasWeak && hasNormal && hasElite && hasBoss)
            {
                working = underworld;
            }
            else
            {
                MainFile.Logger.Warn($"UnderworldOnlyMode skipped for {__instance.GetType().Name}: missing required room buckets.");
            }
        }

        if (UnderworldConfig.GuaranteeLordHadesBoss && __instance is Glory)
        {
            bool hasHades = working.Any(e => e is HadesBoss);
            if (hasHades)
            {
                working = working
                    .Where(e => e.RoomType != RoomType.Boss || e is HadesBoss)
                    .ToList();
            }
        }

        __result = working;
    }
}
