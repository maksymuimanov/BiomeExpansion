using BiomeExpansion.Common.Visuals;
using BiomeExpansion.Content.Tiles.Stones;
using BiomeExpansion.Core.Generation;
using Terraria.ObjectData;

namespace BiomeExpansion.Content.Tiles.Plants;

public class CrimsonInfectedMushroomCaveBulbVines : ModTile
{
    public override string Texture => TextureHelper.DynamicTilesTextures["CrimsonInfectedMushroomCaveBulbVines"];
    
    public override void SetStaticDefaults()
    {
        TileHelper.SetVine(Type, true);
        GenerationTileData.ValidTiles.Add(Type, [ModContent.TileType<CrimsonInfectedMushroomStone>(), ModContent.TileType<CrimsonInfectedMushroomOldStone>()]);
        HitSound = SoundID.Grass;
        DustType = DustID.CrimsonPlants;
        AddMapEntry(Color.Crimson);
    }

    public override bool PreDraw(int i, int j, SpriteBatch spriteBatch) 
    {
        FrameHelper.DrawTileWithGlowMask(spriteBatch, Texture, i, j);
        return false;
	}

    public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
    {
        Tile tile = Framing.GetTileSafely(i, j);
        if (TileGlow.HasBulb(tile.TileFrameX, tile.TileFrameY))
        {
            r = 0.97f;
            g = 0.16f;
            b = 0f;
        }
    }
}