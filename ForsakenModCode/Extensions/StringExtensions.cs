using BaseLib.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

using ForsakenMod.ForsakenModCode.DynamicVars;

namespace ForsakenMod.ForsakenModCode.Extensions;

// =====================================================
// STRING + PATH EXTENSIONS
// =====================================================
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
        var fullPath = Path.Join(MainFile.ResPath, "images", "card_portraits", path);

        if (ResourceLoader.Exists(fullPath))
            return fullPath;

        MainFile.Logger.Info("Missing card image: " + fullPath);
        return Path.Join(MainFile.ResPath, "images", "card_portraits", "card.png");
    }

    public static string BigCardImagePath(this string path)
    {
        var fullPath = Path.Join(MainFile.ResPath, "images", "card_portraits", "big", path);

        if (ResourceLoader.Exists(fullPath))
            return fullPath;

        MainFile.Logger.Info("Missing big card image: " + fullPath);
        return Path.Join(MainFile.ResPath, "images", "card_portraits", "big", "card.png");
    }

    // -------------------------------------------------
    // POWER IMAGES
    // -------------------------------------------------

    public static string PowerImagePath(this string path)
    {
        var fullPath = Path.Join(MainFile.ResPath, "images", "powers", path);

        if (ResourceLoader.Exists(fullPath))
            return fullPath;

        MainFile.Logger.Info("Missing power image: " + fullPath);
        return Path.Join(MainFile.ResPath, "images", "powers", "power.png");
    }

    public static string BigPowerImagePath(this string path)
    {
        var fullPath = Path.Join(MainFile.ResPath, "images", "powers", "big", path);

        if (ResourceLoader.Exists(fullPath))
            return fullPath;

        MainFile.Logger.Info("Missing big power image: " + fullPath);
        return Path.Join(MainFile.ResPath, "images", "powers", "big", "power.png");
    }

    // -------------------------------------------------
    // RELIC IMAGES
    // -------------------------------------------------

    public static string RelicImagePath(this string path)
    {
        var fullPath = Path.Join(MainFile.ResPath, "images", "relics", path);

        if (ResourceLoader.Exists(fullPath))
            return fullPath;

        MainFile.Logger.Info("Missing relic image: " + fullPath);
        return Path.Join(MainFile.ResPath, "images", "relics", "relic.png");
    }

    public static string BigRelicImagePath(this string path)
    {
        var fullPath = Path.Join(MainFile.ResPath, "images", "relics", "big", path);

        if (ResourceLoader.Exists(fullPath))
            return fullPath;

        MainFile.Logger.Info("Missing big relic image: " + fullPath);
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


// =====================================================
// DYNAMIC VAR EXTENSIONS
// =====================================================
public static class DynamicVarExtensions
{
    public static DynamicVar Raise(this DynamicVarSet vars)
    {
        return vars[RaiseDynamicVar.Key];
    }
}
