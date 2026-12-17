using BiomeExpansion.Core.Items;

namespace BiomeExpansion.Content.Items.Placeable.Banners;

public class CrimsonInfectedSmallDiggerBanner : AbstractBannerItem
{
    public override string Texture => TextureHelper.DynamicItemsTextures["CrimsonInfectedDiggerBanner"];

    public override int BannerTileStyle => 11;
}