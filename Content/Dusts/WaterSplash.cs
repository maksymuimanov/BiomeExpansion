namespace BiomeExpansion.Content.Dusts;

/// <summary>
/// The glowing drops that splash out of the water of the infected mushroom biomes.
/// </summary>
public abstract class WaterSplash : GlowingSpore
{
    protected abstract Color SplashColor { get; }

    public override void OnSpawn(Dust dust)
    {
        base.OnSpawn(dust);
        dust.color = SplashColor;
        MakeDrop(dust, 0.12f, 0.45f);
    }
}

public class CorruptionWaterSplash : WaterSplash
{
    protected override Color SplashColor => Color.Lerp(InfectionPalette.CorruptionCore, InfectionPalette.CorruptionTip, Main.rand.NextFloat(0.7f));
}

public class CrimsonWaterSplash : WaterSplash
{
    protected override Color SplashColor => Color.Lerp(InfectionPalette.CrimsonCore, InfectionPalette.CrimsonTip, Main.rand.NextFloat(0.7f));
}
