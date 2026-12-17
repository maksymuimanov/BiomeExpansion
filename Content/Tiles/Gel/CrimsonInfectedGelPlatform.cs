using Terraria.ObjectData;
using BiomeExpansion.Content.Tiles.Biome;
using BiomeExpansion.Content.Tiles.Stones;

namespace BiomeExpansion.Content.Tiles.Gel;

public class CrimsonInfectedGelPlatform : ModTile
{
    public override string Texture => TextureHelper.DynamicTilesTextures["CrimsonInfectedGelPlatform"];

    public override void SetStaticDefaults()
    {
        TileHelper.SetPlatform(this);
        TileObjectData.addTile(Type);
        HitSound = SoundID.Dig;
        DustType = DustID.Crimson;
        AddMapEntry(Color.Crimson);
        //RegisterItemDrop(ModContent.ItemType<Items.Placeable.Gel.CrimsonInfectedGelPlatform>());
    }
}
