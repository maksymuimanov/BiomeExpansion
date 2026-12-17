using System;
using System.Collections.Generic;
using System.Linq;
using BiomeExpansion.Content.Biomes;

namespace BiomeExpansion.Helpers;

public static class BiomeHelper
{
    // Computed on demand: the world size can change between generations in one session.
    public static int SurfaceY => Main.maxTilesY/8 + 10;
    public static readonly ushort[] StoneTiles = [TileID.CorruptSandstone, TileID.Ebonstone, TileID.CrimsonSandstone, TileID.Crimstone, TileID.Stone, TileID.Sandstone, TileID.CorruptSandstone, TileID.CrimsonSandstone, TileID.HardenedSand, TileID.CorruptHardenedSand, TileID.CrimsonHardenedSand];
    public static readonly ushort[] SandTiles = [TileID.Sand, TileID.Ebonsand, TileID.Crimsand];
    public static readonly ushort[] EvilGroundTiles = [TileID.CorruptGrass, TileID.CorruptSandstone, TileID.Ebonsand, TileID.Ebonstone, TileID.CrimsonGrass, TileID.CrimsonSandstone, TileID.Crimsand, TileID.Crimstone];
    public static readonly int[] GrassWalls = [WallID.Grass, WallID.GrassUnsafe, WallID.CorruptGrassEcho, WallID.CorruptGrassUnsafe, WallID.CrimsonGrassEcho, WallID.CrimsonGrassUnsafe, WallID.HallowedGrassEcho, WallID.HallowedGrassUnsafe, WallID.Dirt, WallID.Dirt1Echo, WallID.Dirt2Echo, WallID.Dirt3Echo, WallID.Dirt4Echo, WallID.DirtUnsafe, WallID.DirtUnsafe1, WallID.DirtUnsafe2, WallID.DirtUnsafe3, WallID.DirtUnsafe4, WallID.LivingLeaf];
    public const int MaximumBiomeTileDistance = 10;
    public const int MaximumBiomeTransitionLength = 15;
    // The mossy cave carves up to 52 tiles past the biome bounds, so this must stay larger than that.
    public const int WorldEdgePadding = 100;

    /// <summary>
    /// Finds the horizontal bounds (right bound exclusive) of the first patch of <paramref name="biomeTiles"/> below
    /// <paramref name="startY"/>, ignoring gaps of up to <see cref="MaximumBiomeTileDistance"/> columns.
    /// </summary>
    public static KeyValuePair<int, int> GetBiomeXCoordinates(int startY, ushort[] biomeTiles)
    {
        int endY = startY + startY / 2;
        int originX = FindFirstBiomeColumn(startY, endY, biomeTiles);
        int leftX = FindBiomeEdge(originX, -1, startY, endY, biomeTiles);
        int rightX = FindBiomeEdge(originX, 1, startY, endY, biomeTiles);
        return new KeyValuePair<int, int>(leftX, rightX + 1);
    }

    private static int FindFirstBiomeColumn(int startY, int endY, ushort[] biomeTiles)
    {
        for (int y = startY; y < endY; y++)
        {
            for (int x = 0; x < Main.maxTilesX; x++)
            {
                if (IsBiomeTile(x, y, biomeTiles)) return x;
            }
        }

        return 0;
    }

    private static int FindBiomeEdge(int originX, int direction, int startY, int endY, ushort[] biomeTiles)
    {
        int edgeX = originX;
        for (int x = originX + direction; x >= 0 && x < Main.maxTilesX && Math.Abs(x - edgeX) <= MaximumBiomeTileDistance + 1; x += direction)
        {
            if (ColumnContainsBiomeTile(x, startY, endY, biomeTiles)) edgeX = x;
        }

        return edgeX;
    }

    private static bool ColumnContainsBiomeTile(int x, int startY, int endY, ushort[] biomeTiles)
    {
        for (int y = startY; y < endY; y++)
        {
            if (IsBiomeTile(x, y, biomeTiles)) return true;
        }

        return false;
    }

    private static bool IsBiomeTile(int x, int y, ushort[] biomeTiles)
    {
        Tile tile = Main.tile[x, y];
        return tile.HasTile && biomeTiles.Contains(tile.TileType);
    }

    /// <summary>
    /// Whether the crimson variant of the infection affects the <paramref name="player"/>.
    /// Outside both infected biomes it is the variant that generates in this world, which is the opposite of the world's evil.
    /// </summary>
    public static bool IsCrimsonInfection(Player player)
    {
        if (player.InModBiome<CrimsonInfectedMushroomSurfaceBiome>()) return true;
        if (player.InModBiome<CorruptionInfectedMushroomSurfaceBiome>()) return false;
        return !WorldGen.crimson;
    }

    public static bool IsSpawnNear(int x, int minimumDistance)
    {
        int spawnTileX = Main.maxTilesX / 2;
        return (x + minimumDistance > spawnTileX && x < spawnTileX + minimumDistance) 
            || (x - minimumDistance < spawnTileX && x > spawnTileX - minimumDistance);
    }
}