namespace BiomeExpansion.Content.Waters;

public class CorruptionInfectedMushroomWaterfallStyle : ModWaterfallStyle
{
    public override string Texture => TextureHelper.DynamicWatersTextures["CorruptionInfectedMushroomWaterfallStyle"];

    public override void AddLight(int i, int j)
    {
        Lighting.AddLight(new Vector2(i, j).ToWorldCoordinates(), InfectionPalette.CorruptionTip.ToVector3() * 0.07f);
    }
}