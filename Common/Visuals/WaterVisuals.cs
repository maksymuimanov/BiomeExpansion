using System;
using BiomeExpansion.Content.Waters;
using Terraria.GameContent;

namespace BiomeExpansion.Common.Visuals;

/// <summary>
/// Adds a shimmering surface and slanted shafts of light to the water of the infected mushroom biomes.
/// </summary>
public class WaterVisuals : ModSystem
{
    private const float SurfaceOpacity = 0.2f;
    private const float ShaftOpacity = 0.1f;
    private const float EmittedLight = 0.04f;
    private const int ShaftDepth = 8;
    private const int ColumnWidth = 4;
    private const int SegmentHeight = 8;
    private const int SurfaceGlowHeight = 14;
    private const float FadeSpeed = 0.03f;

    private static Color _color;
    private static float _intensity;

    public override void Load()
    {
        // The first thing drawn in world coordinates after the water.
        On_Main.DrawInfernoRings += DrawWater;
    }

    /// <summary>
    /// Finds the glow color of the water currently shown on the screen.
    /// </summary>
    /// <returns><see langword="false"/> if it is not the water of this mod.</returns>
    public static bool TryGetWaterColor(out Color color)
    {
        bool isCorruption = Main.waterStyle == ModContent.GetInstance<CorruptionInfectedMushroomWaterStyle>().Slot;
        color = isCorruption ? InfectionPalette.CorruptionTip : InfectionPalette.CrimsonTip;
        return isCorruption || Main.waterStyle == ModContent.GetInstance<CrimsonInfectedMushroomWaterStyle>().Slot;
    }

    public static bool IsWater(Tile tile) => tile.LiquidAmount > 0 && tile.LiquidType == LiquidID.Water;

    public override void OnWorldUnload() => _intensity = 0f;

    public override void PostUpdateEverything()
    {
        if (Main.dedServ) return;
        bool isActive = TryGetWaterColor(out Color color);
        if (isActive) _color = color;
        _intensity = MathHelper.Clamp(_intensity + (isActive ? FadeSpeed : -FadeSpeed), 0f, 1f);
    }

    private static void DrawWater(On_Main.orig_DrawInfernoRings orig, Main self)
    {
        if (_intensity > 0f)
        {
            Rectangle area = TileBloomSystem.GetVisibleTiles(ShaftDepth);
            for (int i = area.Left; i < area.Right; i++)
            {
                for (int j = area.Top; j < area.Bottom; j++)
                {
                    if (IsSurface(i, j)) DrawColumn(Main.spriteBatch, i, j);
                }
            }
        }

        orig(self);
    }

    private static bool IsSurface(int i, int j)
    {
        Tile tile = Main.tile[i, j];
        return IsWater(tile) && !WorldGen.SolidTile(i, j) && Main.tile[i, j - 1].LiquidAmount == 0 && !WorldGen.SolidTile(i, j - 1);
    }

    private static void DrawColumn(SpriteBatch spriteBatch, int i, int j)
    {
        // The glow follows the light of the surroundings so that it does not reveal dark caves.
        float brightness = _intensity * Math.Min(Lighting.Brightness(i, j), 1f);
        Vector2 surface = new Vector2(i * 16, j * 16 + 16 - Main.tile[i, j].LiquidAmount / 16);
        Lighting.AddLight(i, j, _color.R / 255f * EmittedLight, _color.G / 255f * EmittedLight, _color.B / 255f * EmittedLight);
        if (brightness < 0.02f) return;

        DrawSurface(spriteBatch, surface, brightness);
        for (int depth = 0; depth < ShaftDepth; depth++)
        {
            int y = j + depth;
            if (!WorldGen.InWorld(i, y) || !IsWater(Main.tile[i, y]) || WorldGen.SolidTile(i, y)) break;
            DrawShafts(spriteBatch, surface, y * 16, _intensity * Math.Min(Lighting.Brightness(i, y), 1f));
        }
    }

    private static void DrawSurface(SpriteBatch spriteBatch, Vector2 surface, float brightness)
    {
        float time = Main.GlobalTimeWrappedHourly;
        Texture2D pixel = TextureAssets.MagicPixel.Value;
        Texture2D gradient = GlowHelper.GradientTexture;
        Vector2 gradientScale = new Vector2(16f / gradient.Width, SurfaceGlowHeight / (float)gradient.Height);
        spriteBatch.Draw(gradient, surface - Main.screenPosition, null, GlowHelper.Additive(_color, brightness * SurfaceOpacity * 0.5f),
            0f, Vector2.Zero, gradientScale, SpriteEffects.FlipVertically, 0f);

        for (int offset = 0; offset < 16; offset += ColumnWidth)
        {
            float x = surface.X + offset;
            float shimmer = Wave(x * 0.07f + time * 1.7f) * Wave(x * 0.031f - time * 1.1f);
            Color color = Color.Lerp(_color, Color.White, shimmer * 0.5f);
            spriteBatch.Draw(pixel, new Vector2(x, surface.Y) - Main.screenPosition, new Rectangle(0, 0, 1, 1),
                GlowHelper.Additive(color, brightness * SurfaceOpacity * (0.3f + 0.7f * shimmer)), 0f, Vector2.Zero, new Vector2(ColumnWidth, 2f), SpriteEffects.None, 0f);
        }
    }

    private static void DrawShafts(SpriteBatch spriteBatch, Vector2 surface, int tileY, float brightness)
    {
        float time = Main.GlobalTimeWrappedHourly;
        Texture2D pixel = TextureAssets.MagicPixel.Value;
        for (int offsetY = 0; offsetY < 16; offsetY += SegmentHeight)
        {
            float top = Math.Max(tileY + offsetY, surface.Y);
            float height = tileY + offsetY + SegmentHeight - top;
            if (height <= 0f) continue;
            float depth = top - surface.Y;
            float fade = 1f - depth / (ShaftDepth * 16f);
            for (int offsetX = 0; offsetX < 16; offsetX += ColumnWidth)
            {
                float x = surface.X + offsetX;
                // Sampling further to the side the deeper it is makes the shafts slanted.
                float slantedX = x + depth * 0.5f;
                float shaft = Wave(slantedX * 0.055f + time * 0.5f) * Wave(slantedX * 0.023f - time * 0.35f);
                float opacity = shaft * shaft * fade * brightness * ShaftOpacity;
                if (opacity < 0.006f) continue;
                spriteBatch.Draw(pixel, new Vector2(x, top) - Main.screenPosition, new Rectangle(0, 0, 1, 1),
                    GlowHelper.Additive(_color, opacity), 0f, Vector2.Zero, new Vector2(ColumnWidth, height), SpriteEffects.None, 0f);
            }
        }
    }

    private static float Wave(float value) => (float)Math.Sin(value) * 0.5f + 0.5f;
}
