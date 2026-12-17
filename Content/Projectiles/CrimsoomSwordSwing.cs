using BiomeExpansion.Core.Particle;
using BiomeExpansion.Core.Projectiles;

namespace BiomeExpansion.Content.Projectiles;

public class CrimsoomSwordSwing : HeavySwordProjectile
{
    protected override string SwordTextureName => "CrimsoomSword";
    protected override Color CoreColor => InfectionPalette.CrimsonCore;
    protected override Color TipColor => InfectionPalette.CrimsonTip;

    protected override void SpawnHitEffect(NPC target)
    {
        ParticleOrchestraHelper.SpawnOnHit(new TerraBladeParticleOrchestraType(), Projectile.owner, target, [new Color(0.6f, 0.1f, 0.1f, 0.6f), new Color(0.9f, 0.6f, 0.1f, 0.6f), new Color(1.0f, 0.9f, 0.0f, 0.6f)], DustID.RedTorch, 20f);
    }
}
