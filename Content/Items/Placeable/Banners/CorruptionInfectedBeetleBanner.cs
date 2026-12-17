using BiomeExpansion.Core.Items;

namespace BiomeExpansion.Content.Items.Placeable.Banners;

public class CorruptionInfectedBeetleBanner : AbstractBannerItem
{
    public override string Texture => TextureHelper.DynamicItemsTextures["CorruptionInfectedBeetleBanner"];
    
    public override int BannerTileStyle => 15;
}