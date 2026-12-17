using System;
using BiomeExpansion.Common.Systems;
using BiomeExpansion.Content.Tiles.Biome;
using Terraria.GameContent.Drawing;

namespace BiomeExpansion.Common.Visuals;

/// <summary>
/// Draws the blooms of the tiles in <see cref="TileGlow"/> and the glowing spots of the giant mushroom trees on top of the finished tiles,
/// and the halos of these trees behind them.
/// </summary>
public class TileBloomSystem : ModSystem
{
    private const int ScanPadding = 8;
    private const float TreeHaloSize = 220f;
    private const float TreeHaloOpacity = 0.14f;
    private const float TreeSpotOpacity = 0.7f;
    private const int TreeTopFrameX = 22;
    private const int TreeTopWidth = 112;
    private const int TreeTopHeight = 94;

    public override void Load()
    {
        // Draws the trunks and the foliage, so anything drawn right before it ends up behind the whole tree.
        On_Main.DoDraw_Tiles_NonSolid += DrawTreeHalos;
    }

    public override void Unload() => GlowHelper.Unload();

    private static bool CanHaveTrees
    {
        get
        {
            BiomeTileCounterSystem counter = ModContent.GetInstance<BiomeTileCounterSystem>();
            return counter.CorruptionInfectedMushroomSurfaceBiomeTileCount > 0 || counter.CrimsonInfectedMushroomSurfaceBiomeTileCount > 0;
        }
    }

    public static Rectangle GetVisibleTiles(int padding = ScanPadding)
    {
        int left = Math.Max((int)(Main.screenPosition.X / 16f) - padding, 1);
        int right = Math.Min((int)((Main.screenPosition.X + Main.screenWidth) / 16f) + padding, Main.maxTilesX - 2);
        int top = Math.Max((int)(Main.screenPosition.Y / 16f) - padding, 1);
        int bottom = Math.Min((int)((Main.screenPosition.Y + Main.screenHeight) / 16f) + padding, Main.maxTilesY - 2);
        return new Rectangle(left, top, right - left + 1, bottom - top + 1);
    }

    private static void DrawTreeHalos(On_Main.orig_DoDraw_Tiles_NonSolid orig, Main self)
    {
        if (CanHaveTrees)
        {
            Rectangle area = GetVisibleTiles();
            for (int i = area.Left; i < area.Right; i++)
            {
                for (int j = area.Top; j < area.Bottom; j++)
                {
                    Tile tile = Main.tile[i, j];
                    if (!tile.HasTile || tile.TileType != TileID.Trees || tile.TileFrameX != TreeTopFrameX || !TryGetInfectedTree(i, j, tile, out bool isCorruption)) continue;
                    Color color = isCorruption ? InfectionPalette.CorruptionTip : InfectionPalette.CrimsonTip;
                    Vector2 center = new Vector2(i * 16 + 8, j * 16 - 24) - Main.screenPosition;
                    GlowHelper.DrawBloom(Main.spriteBatch, center, color, TreeHaloSize, TreeHaloOpacity * TileGlow.GetPulse(i, j));
                }
            }
        }

        orig(self);
    }

    public override void PostDrawTiles()
    {
        Rectangle area = GetVisibleTiles();
        bool canHaveTrees = CanHaveTrees;
        SpriteBatch spriteBatch = Main.spriteBatch;
        spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None,
            Main.Rasterizer, null, Main.GameViewMatrix.TransformationMatrix);
        for (int i = area.Left; i < area.Right; i++)
        {
            for (int j = area.Top; j < area.Bottom; j++)
            {
                Tile tile = Main.tile[i, j];
                if (!tile.HasTile) continue;
                if (TileGlow.Glows.TryGetValue(tile.TileType, out TileGlow.Glow glow)) DrawBloom(spriteBatch, i, j, tile, glow);
                else if (canHaveTrees && tile.TileType == TileID.Trees) DrawTreeGlow(spriteBatch, i, j, tile);
            }
        }

        spriteBatch.End();
    }

    private static void DrawBloom(SpriteBatch spriteBatch, int i, int j, Tile tile, TileGlow.Glow glow)
    {
        if (glow.BloomSize <= 0f || !TileDrawing.IsVisible(tile)) return;
        if (glow.IsBloomSource != null && !glow.IsBloomSource(tile.TileFrameX, tile.TileFrameY)) return;
        Vector2 center = new Vector2(i * 16 + 8, j * 16 + 8) + glow.BloomOffset - Main.screenPosition;
        GlowHelper.DrawBloom(spriteBatch, center, glow.Color, glow.BloomSize, glow.BloomOpacity * TileGlow.GetPulse(i, j));
    }

    /// <summary>
    /// Whether the tile is the visible foliage of a giant mushroom tree, and which infection it belongs to.
    /// </summary>
    private static bool TryGetInfectedTree(int i, int j, Tile tile, out bool isCorruption)
    {
        isCorruption = false;
        if (tile.TileFrameY < 198 || !TileDrawing.IsVisible(tile)) return false;
        WorldGen.GetTreeBottom(i, j, out int bottomX, out int bottomY);
        if (!WorldGen.InWorld(bottomX, bottomY)) return false;
        int ground = Main.tile[bottomX, bottomY].TileType;
        isCorruption = ground == ModContent.TileType<CorruptionInfectedMushroomGrass>();
        return isCorruption || ground == ModContent.TileType<CrimsonInfectedMushroomGrass>();
    }

    /// <summary>
    /// The game has no hook for tree foliage, so this repeats its placement, including the swaying in the wind.
    /// </summary>
    private static void DrawTreeGlow(SpriteBatch spriteBatch, int i, int j, Tile tile)
    {
        if (tile.TileFrameX is not (TreeTopFrameX or 44 or 66) || !TryGetInfectedTree(i, j, tile, out bool isCorruption)) return;

        bool isTop = tile.TileFrameX == TreeTopFrameX;
        string texture = $"BiomeExpansion/Assets/Trees/Giant{(isCorruption ? "Corruption" : "Crimson")}InfectedMushroom{(isTop ? "Tops" : "Branches")}";
        if (!GlowHelper.TryGetGlowMask(texture, out Texture2D glowMask)) return;

        TileDrawing drawer = Main.instance.TilesRenderer;
        float wind = tile.WallType > WallID.None ? 0f : drawer.GetWindCycle(i, j, drawer._treeWindCounter);
        int frame = WorldGen.GetTreeFrame(tile);
        Vector2 position = new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y);
        Rectangle source;
        Vector2 origin;
        float rotation = wind * 0.06f;
        if (isTop)
        {
            source = new Rectangle(frame * (TreeTopWidth + 2), 0, TreeTopWidth, TreeTopHeight);
            origin = new Vector2(TreeTopWidth / 2f, TreeTopHeight);
            position += new Vector2(8f + wind * 2f, 16f + Math.Abs(wind) * 2f);
            rotation = wind * 0.08f;
        }
        else if (tile.TileFrameX == 44)
        {
            source = new Rectangle(0, frame * 42, 40, 40);
            origin = new Vector2(40f, 24f);
            position += new Vector2(16f + Math.Max(wind, 0f) + Math.Abs(wind) * 2f, 12f);
        }
        else
        {
            source = new Rectangle(42, frame * 42, 40, 40);
            origin = new Vector2(0f, 30f);
            position += new Vector2(Math.Min(wind, 0f) - Math.Abs(wind) * 2f, 18f);
        }

        spriteBatch.Draw(glowMask, position, source, TileGlow.GetMaskColor(i, j) * TreeSpotOpacity, rotation, origin, 1f, SpriteEffects.None, 0f);
    }
}
