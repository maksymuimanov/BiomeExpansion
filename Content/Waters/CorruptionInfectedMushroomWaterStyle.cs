using BiomeExpansion.Content.Dusts;
using ReLogic.Content;

namespace BiomeExpansion.Content.Waters;

public class CorruptionInfectedMushroomWaterStyle : ModWaterStyle
{
    public override string Texture => TextureHelper.DynamicWatersTextures["CorruptionInfectedMushroomWaterStyle"];

    public override int ChooseWaterfallStyle()
    {
        return ModContent.GetInstance<CorruptionInfectedMushroomWaterfallStyle>().Slot;
    }

    public override int GetSplashDust()
    {
        return ModContent.DustType<CorruptionWaterSplash>();
    }

    public override int GetDropletGore()
    {
        return ModContent.GoreType<CorruptionInfectedMushroomDroplet>();
    }
        
    public override void LightColorMultiplier(ref float r, ref float g, ref float b)
    {
        r = 0.96f;
        g = 0.92f;
        b = 1f;
    }

    public override Color BiomeHairColor()
    {
        return Color.Lerp(Color.MediumPurple, Color.Purple, 0.75f);
    }

    public override Asset<Texture2D> GetRainTexture()
    {
        return Mod.Assets.Request<Texture2D>("Assets/Rains/CorruptionInfectedMushroomRain");
    }

    public override byte GetRainVariant()
    {
        return (byte) Main.rand.Next(3);
    }
}