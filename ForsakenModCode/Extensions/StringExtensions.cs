using BaseLib.Extensions;
using Godot;

namespace ForsakenMod.ForsakenModCode.Extensions;

// Mostly utilities to get asset paths + naming helpers.
public static class StringExtensions
{
    // -------------------------------------------------
    // NAMING HELPERS
    // -------------------------------------------------

    public static string CleanCardName(this string id)
    {
        if (string.IsNullOrEmpty(id))
            return id;

        // Remove BaseLib mod prefix (everything before '-')
        id = id.RemovePrefix();

        // Remove Forsaken internal prefix
        if (id.StartsWith("FORSAKEN_"))
            id = id.Substring("FORSAKEN_".Length);

        // Optional: remove _CARD suffix (comment out if you want to keep it)
        // if (id.EndsWith("_CARD"))
        //     id = id.Substring(0, id.Length - "_CARD".Length);

        return id.ToLowerInvariant();
    }

    // -------------------------------------------------
    // GENERIC IMAGE PATH
    // -------------------------------------------------

    public static string ImagePath(this string path)
    {
        return Path.Join(MainFile.ResPath, "images", path);
    }

    // -------------------------------------------------
    // CARD IMAGES
    // -------------------------------------------------

    public static string CardImagePath(this string path)
    {
        path = Path.Join(MainFile.ResPath, "images", "card_portraits", path);
        if (ResourceLoader.Exists(path)) return path;

        MainFile.Logger.Info("Could not find card image path: " + path);
        return Path.Join(MainFile.ResPath, "images", "card_portraits", "card.png");
    }

    public static string BigCardImagePath(this string path)
    {
        path = Path.Join(MainFile.ResPath, "images", "card_portraits", "big", path);
        if (ResourceLoader.Exists(path)) return path;

        MainFile.Logger.Info("Could not find big card image path: " + path);
        return Path.Join(MainFile.ResPath, "images", "card_portraits", "big", "card.png");
    }

    // -------------------------------------------------
    // POWER IMAGES
    // -------------------------------------------------

    public static string PowerImagePath(this string path)
    {
        path = Path.Join(MainFile.ResPath, "images", "powers", path);
        if (ResourceLoader.Exists(path)) return path;

        MainFile.Logger.Info("Could not find power image path: " + path);
        return Path.Join(MainFile.ResPath, "images", "powers", "power.png");
    }

    public static string BigPowerImagePath(this string path)
    {
        path = Path.Join(MainFile.ResPath, "images", "powers", "big", path);
        if (ResourceLoader.Exists(path)) return path;

        MainFile.Logger.Info("Could not find big power image path: " + path);
        return Path.Join(MainFile.ResPath, "images", "powers", "big", "power.png");
    }

    // -------------------------------------------------
    // RELIC IMAGES
    // -------------------------------------------------

    public static string RelicImagePath(this string path)
    {
        path = Path.Join(MainFile.ResPath, "images", "relics", path);
        if (ResourceLoader.Exists(path)) return path;

        MainFile.Logger.Info("Could not find relic image path: " + path);
        return Path.Join(MainFile.ResPath, "images", "relics", "relic.png");
    }

    public static string BigRelicImagePath(this string path)
    {
        path = Path.Join(MainFile.ResPath, "images", "relics", "big", path);
        if (ResourceLoader.Exists(path)) return path;

        MainFile.Logger.Info("Could not find big relic image path: " + path);
        return Path.Join(MainFile.ResPath, "images", "relics", "big", "relic.png");
    }

    // -------------------------------------------------
    // CHARACTER UI
    // -------------------------------------------------

    public static string CharacterUiPath(this string path)
    {
        return Path.Join(MainFile.ResPath, "images", "charui", path);
    }
}