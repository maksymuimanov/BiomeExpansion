using BiomeExpansion.Core.Items;

namespace BiomeExpansion.Content.Items.Placeable.Banners;

public class InfectedAnglerFishSkeletonBanner : AbstractBannerItem
{
    public override string Texture => TextureHelper.DynamicItemsTextures["InfectedAnglerFishSkeletonBanner"];
    
    public override int BannerTileStyle => 14;
}