using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BiomeExpansion.Helpers;

public static class TextureHelper
{
    public static readonly Dictionary<string, string> DynamicItemsTextures = [];
    public static readonly Dictionary<string, string> DynamicTilesTextures = [];
    public static readonly Dictionary<string, string> DynamicBuffsTextures = [];
    public static readonly Dictionary<string, string> DynamicMinionsTextures = [];
    public static readonly Dictionary<string, string> DynamicProjectilesTextures = [];
    public static readonly Dictionary<string, string> DynamicRainsTextures = [];
    public static readonly Dictionary<string, string> DynamicTreesTextures = [];
    public static readonly Dictionary<string, string> DynamicWallsTextures = [];
    public static readonly Dictionary<string, string> DynamicWatersTextures = [];
    public static readonly Dictionary<string, string> DynamicSkiesTextures = [];
    public static readonly Dictionary<string, string> DynamicNPCsTextures = [];
    public static readonly Dictionary<string, string> DynamicBackgroundsTextures = [];
    public static readonly Dictionary<string, string> DynamicBestiaryTextures = [];
    public const string AssetsLocation = "BiomeExpansion/Assets";
    public const string ItemsAssetsLocation = $"{AssetsLocation}/Items";
    public const string TilesAssetsLocation = $"{AssetsLocation}/Tiles";
    public const string BuffsAssetsLocation = $"{AssetsLocation}/Buffs";
    public const string MinionsAssetsLocation = $"{AssetsLocation}/Minions";
    public const string ProjectilesAssetsLocation = $"{AssetsLocation}/Projectiles";
    public const string RainsAssetsLocation = $"{AssetsLocation}/Rains";
    public const string TreesAssetsLocation = $"{AssetsLocation}/Trees";
    public const string WallsAssetsLocation = $"{AssetsLocation}/Walls";
    public const string WatersAssetsLocation = $"{AssetsLocation}/Waters";
    public const string SkiesAssetsLocation = $"{AssetsLocation}/Skies";
    public const string NPCsAssetsLocation = $"{AssetsLocation}/NPCs";
    public const string GoresAssetsLocation = $"{AssetsLocation}/Gores";
    public const string BackgroundsAssetsLocation = $"{AssetsLocation}/Backgrounds";
    public const string BestiaryAssetsLocation = $"{AssetsLocation}/Bestiary";

    /// <summary>
    /// Indexes the textures packaged with the mod by file name, so content can find them regardless of subfolder.
    /// Reads the packaged file list, so it also works for players who do not have the mod's source code.
    /// </summary>
    public static void LoadDynamicTextures(Mod mod)
    {
        // Sorted so that the winner between equally named textures does not depend on the packaging order.
        string[] texturePaths = mod.GetFileNames()
            .Where(path => Path.GetExtension(path) is ".rawimg" or ".png")
            .Select(path => $"{mod.Name}/{Path.ChangeExtension(path, null)}")
            .Order(StringComparer.Ordinal)
            .ToArray();
        LoadDynamicTextures(texturePaths, ItemsAssetsLocation, DynamicItemsTextures);
        LoadDynamicTextures(texturePaths, TilesAssetsLocation, DynamicTilesTextures);
        LoadDynamicTextures(texturePaths, BuffsAssetsLocation, DynamicBuffsTextures);
        LoadDynamicTextures(texturePaths, MinionsAssetsLocation, DynamicMinionsTextures);
        LoadDynamicTextures(texturePaths, ProjectilesAssetsLocation, DynamicProjectilesTextures);
        LoadDynamicTextures(texturePaths, RainsAssetsLocation, DynamicRainsTextures);
        LoadDynamicTextures(texturePaths, TreesAssetsLocation, DynamicTreesTextures);
        LoadDynamicTextures(texturePaths, WallsAssetsLocation, DynamicWallsTextures);
        LoadDynamicTextures(texturePaths, WatersAssetsLocation, DynamicWatersTextures);
        LoadDynamicTextures(texturePaths, SkiesAssetsLocation, DynamicSkiesTextures);
        LoadDynamicTextures(texturePaths, NPCsAssetsLocation, DynamicNPCsTextures);
        LoadDynamicTextures(texturePaths, BackgroundsAssetsLocation, DynamicBackgroundsTextures);
        LoadDynamicTextures(texturePaths, BestiaryAssetsLocation, DynamicBestiaryTextures);
    }

    private static void LoadDynamicTextures(string[] texturePaths, string location, Dictionary<string, string> cache)
    {
        cache.Clear();
        foreach (string texturePath in texturePaths)
        {
            if (texturePath.StartsWith($"{location}/", StringComparison.Ordinal))
                cache[Path.GetFileName(texturePath)] = texturePath;
        }
    }
}
