using BiomeExpansion.Content.Biomes;
using BiomeExpansion.Content.Dusts;

namespace BiomeExpansion.Common.Visuals;

/// <summary>
/// Fills the air of the infected mushroom biomes with floating spores.
/// </summary>
public class BiomeAmbiencePlayer : ModPlayer
{
    private const int SpawnRarity = 16;
    private const int BubbleRarity = 10;

    public override void PostUpdate()
    {
        if (Main.dedServ || Player.whoAmI != Main.myPlayer) return;
        SpawnBubbles();
        if (!Main.rand.NextBool(SpawnRarity)) return;
        Color color;
        if (Player.InModBiome<CorruptionInfectedMushroomSurfaceBiome>())
            color = Main.rand.NextBool(3) ? InfectionPalette.CorruptionTip : InfectionPalette.CorruptionCore;
        else if (Player.InModBiome<CrimsonInfectedMushroomSurfaceBiome>())
            color = Main.rand.NextBool(3) ? InfectionPalette.CrimsonCore : InfectionPalette.CrimsonTip;
        else
            return;

        Vector2 position = GetRandomPosition();
        Point tilePosition = position.ToTileCoordinates();
        if (!WorldGen.InWorld(tilePosition.X, tilePosition.Y, 5)) return;
        Tile tile = Main.tile[tilePosition.X, tilePosition.Y];
        if (WorldGen.SolidTile(tile) || tile.LiquidAmount > 0) return;
        float wind = tilePosition.Y < Main.worldSurface ? Main.windSpeedCurrent * 1.5f : 0f;
        Vector2 velocity = new Vector2(wind + Main.rand.NextFloat(-0.3f, 0.3f), Main.rand.NextFloat(-0.6f, -0.15f));
        GlowingSpore.SpawnAmbient(position, velocity, color, Main.rand.NextFloat(0.4f, 0.8f));
    }

    private static void SpawnBubbles()
    {
        if (!Main.rand.NextBool(BubbleRarity) || !WaterVisuals.TryGetWaterColor(out Color color)) return;
        Vector2 position = GetRandomPosition();
        Point tilePosition = position.ToTileCoordinates();
        if (!WorldGen.InWorld(tilePosition.X, tilePosition.Y, 5)) return;
        Tile tile = Main.tile[tilePosition.X, tilePosition.Y];
        if (WaterVisuals.IsWater(tile) && !WorldGen.SolidTile(tile))
            GlowingSpore.SpawnBubble(position, color, Main.rand.NextFloat(0.3f, 0.6f));
    }

    private static Vector2 GetRandomPosition()
    {
        return Main.screenPosition + new Vector2(Main.rand.NextFloat(-0.1f, 1.1f) * Main.screenWidth, Main.rand.NextFloat(1.05f) * Main.screenHeight);
    }
}
