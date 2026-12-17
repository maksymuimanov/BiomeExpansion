using BiomeExpansion.Core.Items;

namespace BiomeExpansion.Content.Items.Placeable.Banners;

public class CorruptionInfectedAnglerFishBanner : AbstractBannerItem
{
    public override string Texture => TextureHelper.DynamicItemsTextures["CorruptionInfectedAnglerFishBanner"];
    
    public override int BannerTileStyle => 12;
}