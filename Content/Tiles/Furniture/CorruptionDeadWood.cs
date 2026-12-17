namespace BiomeExpansion.Content.Tiles.Furniture
{
    public class CorruptionDeadWood : ModTile
    {
        public override string Texture => TextureHelper.DynamicTilesTextures["CorruptionDeadWood"];

        public override void SetStaticDefaults()
        {
            TileHelper.SetWood(Type);
            HitSound = SoundID.Dig;
            DustType = DustID.Shadewood;
            AddMapEntry(Color.Brown);
            RegisterItemDrop(ModContent.ItemType<Items.Placeable.Furniture.CorruptionDeadWood>());
        }
    }
}
