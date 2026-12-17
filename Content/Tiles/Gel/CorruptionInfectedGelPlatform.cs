using Terraria.ObjectData;
using BiomeExpansion.Content.Tiles.Biome;
using BiomeExpansion.Content.Tiles.Stones;

namespace BiomeExpansion.Content.Tiles.Gel;

public class CorruptionInfectedGelPlatform : ModTile
{
    public override string Texture => TextureHelper.DynamicTilesTextures["CorruptionInfectedGelPlatform"];

    public override void SetStaticDefaults()
    {
        TileHelper.SetPlatform(this);
        TileObjectData.addTile(Type);
        HitSound = SoundID.Dig;
        DustType = DustID.Corruption;
        AddMapEntry(Color.Purple);
        RegisterItemDrop(ModContent.ItemType<Items.Placeable.Gel.CorruptionInfectedGelPlatform>());
    }
}
