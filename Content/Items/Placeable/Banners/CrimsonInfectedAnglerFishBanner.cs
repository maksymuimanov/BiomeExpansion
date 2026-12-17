using BiomeExpansion.Core.Items;

namespace BiomeExpansion.Content.Items.Placeable.Banners;

public class CrimsonInfectedAnglerFishBanner : AbstractBannerItem
{
    public override string Texture => TextureHelper.DynamicItemsTextures["CrimsonInfectedAnglerFishBanner"];
    
    public override int BannerTileStyle => 13;
}