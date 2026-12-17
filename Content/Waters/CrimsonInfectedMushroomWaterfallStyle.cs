namespace BiomeExpansion.Content.Waters;

public class CrimsonInfectedMushroomWaterfallStyle : ModWaterfallStyle
{
    public override string Texture => TextureHelper.DynamicWatersTextures["CrimsonInfectedMushroomWaterfallStyle"];

    public override void AddLight(int i, int j)
    {
        Lighting.AddLight(new Vector2(i, j).ToWorldCoordinates(), InfectionPalette.CrimsonTip.ToVector3() * 0.07f);
    }
}