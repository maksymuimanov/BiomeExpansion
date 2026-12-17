using BiomeExpansion.Core.Items;

namespace BiomeExpansion.Content.Items.Placeable.Banners;

public class CrimsonInfectedBeetleBanner : AbstractBannerItem
{
    public override string Texture => TextureHelper.DynamicItemsTextures["CrimsonInfectedBeetleBanner"];
    
    public override int BannerTileStyle => 16;
}