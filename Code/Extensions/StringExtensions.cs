using Godot;

namespace UnderworldIncursion.Code.Extensions;

public static class StringExtensions
{
    public static string MonsterScenePath(this string sceneFileName)
    {
        return $"{MainFile.ResPath}/scenes/creature_visuals/{sceneFileName}";
    }

    public static string EncounterScenePath(this string sceneFileName)
    {
        return $"{MainFile.ResPath}/scenes/encounters/{sceneFileName}";
    }

    public static string EventBackgroundPath(this string imageFileName)
    {
        return $"{MainFile.ResPath}/images/events/{imageFileName}";
    }

    public static string PowerImagePath(this string imageFileName)
    {
        string path = $"{MainFile.ResPath}/images/powers/{imageFileName}";
        if (ResourceLoader.Exists(path))
        {
            return path;
        }

        MainFile.Logger.Warn($"Could not find power icon at {path}, falling back to default.");
        return $"{MainFile.ResPath}/images/powers/underworld_armor_power.png";
    }

    public static string BigPowerImagePath(this string imageFileName)
    {
        string path = $"{MainFile.ResPath}/images/powers/big/{imageFileName}";
        if (ResourceLoader.Exists(path))
        {
            return path;
        }

        return imageFileName.PowerImagePath();
    }

    public static string RelicImagePath(this string imageFileName)
    {
        string path = $"{MainFile.ResPath}/images/relics/{imageFileName}";
        if (ResourceLoader.Exists(path))
        {
            return path;
        }

        MainFile.Logger.Warn($"Could not find relic icon at {path}, falling back to default.");
        return $"{MainFile.ResPath}/images/relics/bouldys_friendship.png";
    }

    public static string BigRelicImagePath(this string imageFileName)
    {
        string path = $"{MainFile.ResPath}/images/relics/big/{imageFileName}";
        if (ResourceLoader.Exists(path))
        {
            return path;
        }

        return imageFileName.RelicImagePath();
    }

    public static string UiPath(this string fileName)
    {
        return $"{MainFile.ResPath}/images/ui/{fileName}";
    }
}
