namespace BiomeExpansion.Content.Tiles.Furniture
{
    public class CrimsonDeadWood : ModTile
    {
        public override string Texture => TextureHelper.DynamicTilesTextures["CrimsonDeadWood"];

        public override void SetStaticDefaults()
        {
            TileHelper.SetWood(Type);
            HitSound = SoundID.Dig;
            DustType = DustID.Shadewood;
            AddMapEntry(Color.Brown);
            RegisterItemDrop(ModContent.ItemType<Items.Placeable.Furniture.CrimsonDeadWood>());
        }
    }
}
