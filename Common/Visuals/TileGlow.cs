using System;
using System.Collections.Generic;
using BiomeExpansion.Content.Tiles.Biome;
using BiomeExpansion.Content.Tiles.Furniture;
using BiomeExpansion.Content.Tiles.Plants;
using BiomeExpansion.Content.Tiles.Stones;
using Terraria.GameContent.Drawing;

namespace BiomeExpansion.Common.Visuals;

/// <summary>
/// Draws the glow masks of the mod's tiles and makes them emit light. Their blooms are drawn by <see cref="TileBloomSystem"/>.
/// </summary>
public class TileGlow : GlobalTile
{
    /// <param name="Color">The color of the light and bloom.</param>
    /// <param name="Light">The strength of the emitted light. 0 for tiles that set their own light.</param>
    /// <param name="DrawsMask">Whether to draw the glow mask here. False for tiles that draw it themselves.</param>
    /// <param name="BloomSize">The diameter of the bloom in pixels, or 0 for none.</param>
    /// <param name="BloomOpacity">The opacity of the bloom.</param>
    /// <param name="IsBloomSource">Tells by tile frame whether a bloom is centered on the tile. Null if every tile has one.</param>
    /// <param name="BloomOffset">Where the bloom is centered, relative to the center of the tile.</param>
    public readonly record struct Glow(Color Color, float Light = 0f, bool DrawsMask = false, float BloomSize = 0f, float BloomOpacity = 0f,
        Func<int, int, bool> IsBloomSource = null, Vector2 BloomOffset = default);

    /// <summary>
    /// How bright the glow masks of blocks, plants and trees are, from 0 to 1.
    /// </summary>
    private const float MaskOpacity = 0.5f;

    public static readonly Dictionary<int, Glow> Glows = [];

    public override void SetStaticDefaults()
    {
        Glows.Clear();
        AddPlantGlows();
        AddBlockGlows();
        AddFlameGlows();
    }

    private static void AddPlantGlows()
    {
        AddPair<CorruptionInfectedMushroomTallGrass, CrimsonInfectedMushroomTallGrass>(new Glow(default, 0.06f, false, 34f, 0.08f));
        AddPair<CorruptionInfectedSmallMushroom, CrimsonInfectedSmallMushroom>(new Glow(default, 0.09f, false, 44f, 0.11f));
        AddPair<CorruptionInfectedMushroomOats, CrimsonInfectedMushroomOats>(
            new Glow(default, 0.07f, false, 40f, 0.1f, (_, frameY) => frameY == 0));
        AddPair<CorruptionInfectedMushroomCaveTallGrass, CrimsonInfectedMushroomCaveTallGrass>(
            new Glow(default, 0.09f, false, 44f, 0.11f, (_, frameY) => frameY == 0));
        AddPair<GiantDeadCorruptionInfectedMushroom, GiantDeadCrimsonInfectedMushroom>(
            new Glow(default, 0.07f, false, 130f, 0.1f, (frameX, frameY) => frameX % 90 == 36 && frameY == 36));
        AddPair<CorruptionInfectedMushroomCaveBulbVines, CrimsonInfectedMushroomCaveBulbVines>(
            new Glow(default, 0f, false, 56f, 0.2f, HasBulb));
        AddPair<CorruptionInfectedMushroomCaveVines, CrimsonInfectedMushroomCaveVines>(new Glow(default, 0.06f));
        AddPair<CorruptionInfectedMushroomCaveThorns, CrimsonInfectedMushroomCaveThorns>(new Glow(default, 0.07f, true));
        AddPair<CorruptionInfectedMushroomCaveBigPlant, CrimsonInfectedMushroomCaveBigPlant>(
            new Glow(default, 0.09f, true, 90f, 0.11f, (frameX, frameY) => frameX % 36 == 0 && frameY is 18 or 54, new Vector2(8f, 0f)));
        AddPair<CorruptionInfectedMushroomCaveBigMushroom, CrimsonInfectedMushroomCaveBigMushroom>(
            new Glow(default, 0.09f, true, 90f, 0.11f, (frameX, frameY) => frameX % 54 == 18 && frameY == 18));
        AddPair<CorruptionInfectedMushroomLyingStem, CrimsonInfectedMushroomLyingStem>(
            new Glow(default, 0.07f, true, 70f, 0.07f, (frameX, frameY) => frameX % 54 == 18 && frameY == 0));
    }

    private static void AddBlockGlows()
    {
        Add<CorruptionInfectedMushroomRock>(new Glow(InfectionPalette.CorruptionTip, 0.05f, true));
        Add<CorruptionDeadWoodPlatform>(new Glow(InfectionPalette.CorruptionTip, 0.05f, true));
        Add<CrimsonDeadWoodPlatform>(new Glow(InfectionPalette.CrimsonTip, 0.05f, true));
        Add<CorruptoomOre>(new Glow(InfectionPalette.CorruptionCore, 0.12f, true));
        Add<CrimsoomOre>(new Glow(InfectionPalette.CrimsonCore, 0.12f, true));
        Add<Layer2Stone1>(new Glow(InfectionPalette.DeepStone, 0.06f, true));
        Add<Layer2Stone2>(new Glow(InfectionPalette.DeepStone, 0.1f, true));
    }

    /// <summary>
    /// The blooms of light sources are centered on their flames and only appear while they are lit.
    /// </summary>
    private static void AddFlameGlows()
    {
        AddFlamePair<CorruptionInfectedMushroomWoodTorch, CrimsonInfectedMushroomWoodTorch>(70f, (frameX, _) => frameX < 66, new Vector2(0f, -4f));
        AddFlamePair<CorruptionInfectedMushroomWoodCandle, CrimsonInfectedMushroomWoodCandle>(60f, (frameX, _) => frameX < 18, new Vector2(0f, -4f));
        AddFlamePair<CorruptionInfectedMushroomWoodLamp, CrimsonInfectedMushroomWoodLamp>(90f, (frameX, frameY) => frameX < 18 && frameY % 54 == 0);
        AddFlamePair<CorruptionInfectedMushroomWoodLantern, CrimsonInfectedMushroomWoodLantern>(80f, (frameX, frameY) => frameX < 18 && frameY % 36 == 18);
        AddFlamePair<CorruptionInfectedMushroomWoodCandelabra, CrimsonInfectedMushroomWoodCandelabra>(90f, (frameX, frameY) => frameX == 0 && frameY % 36 == 0, new Vector2(8f, 0f));
        AddFlamePair<CorruptionInfectedMushroomWoodChandelier, CrimsonInfectedMushroomWoodChandelier>(120f, (frameX, frameY) => frameX == 18 && frameY % 54 == 18);
        AddFlamePair<CorruptionInfectedMushroomWoodCampfire, CrimsonInfectedMushroomWoodCampfire>(130f, (frameX, frameY) => frameX % 54 == 18 && frameY == 0, new Vector2(0f, 4f));
        AddPair<CorruptionInfectedFairyLantern, CrimsonInfectedFairyLantern>(new Glow(default, 0f, false, 70f, 0.4f, (_, frameY) => frameY % 36 == 18));
    }

    private static void AddPair<TCorruption, TCrimson>(Glow glow) where TCorruption : ModTile where TCrimson : ModTile
    {
        Add<TCorruption>(glow with { Color = InfectionPalette.CorruptionTip });
        Add<TCrimson>(glow with { Color = InfectionPalette.CrimsonTip });
    }

    private static void AddFlamePair<TCorruption, TCrimson>(float bloomSize, Func<int, int, bool> isBloomSource, Vector2 bloomOffset = default)
        where TCorruption : ModTile where TCrimson : ModTile
    {
        Glow glow = new(default, 0f, false, bloomSize, 0.45f, isBloomSource, bloomOffset);
        Add<TCorruption>(glow with { Color = InfectionPalette.CorruptionFlame });
        Add<TCrimson>(glow with { Color = InfectionPalette.CrimsonFlame });
    }

    private static void Add<T>(Glow glow) where T : ModTile
    {
        int type = ModContent.TileType<T>();
        Glows[type] = glow;
        if (glow.Light > 0f) Main.tileLighted[type] = true;
    }

    /// <summary>
    /// Whether a frame of the bulb vines has a glowing bulb on it.
    /// </summary>
    public static bool HasBulb(int frameX, int frameY)
    {
        return frameY >= 72
            || (frameX is >= 18 and <= 54 && frameY == 36)
            || (frameX is >= 108 and <= 144 && frameY == 54)
            || frameX is 162 or 216;
    }

    /// <summary>
    /// A pulse that travels across neighboring tiles like a wave instead of making them all blink at once.
    /// </summary>
    public static float GetPulse(int i, int j) => GlowHelper.Pulse(i * 0.35f + j * 0.25f);

    public static Color GetMaskColor(int i, int j) => Color.White * (GetPulse(i, j) * MaskOpacity);

    public override void ModifyLight(int i, int j, int type, ref float r, ref float g, ref float b)
    {
        if (!Glows.TryGetValue(type, out Glow glow) || glow.Light <= 0f) return;
        Vector3 light = glow.Color.ToVector3() * glow.Light;
        r = MathHelper.Max(r, light.X);
        g = MathHelper.Max(g, light.Y);
        b = MathHelper.Max(b, light.Z);
    }

    public override void PostDraw(int i, int j, int type, SpriteBatch spriteBatch)
    {
        if (!Glows.TryGetValue(type, out Glow glow) || !glow.DrawsMask || !TileDrawing.IsVisible(Main.tile[i, j])) return;
        if (GlowHelper.TryGetGlowMask(TileLoader.GetTile(type).Texture, out Texture2D glowMask))
            FrameHelper.DrawTileGlowMask(spriteBatch, glowMask, i, j, GetMaskColor(i, j));
    }
}
