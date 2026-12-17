using BiomeExpansion.Core.Particle;
using BiomeExpansion.Core.Projectiles;

namespace BiomeExpansion.Content.Projectiles;

public class CorruptoomSwordSwing : HeavySwordProjectile
{
    protected override string SwordTextureName => "CorruptoomSword";
    protected override Color CoreColor => InfectionPalette.CorruptionCore;
    protected override Color TipColor => InfectionPalette.CorruptionTip;

    protected override void SpawnHitEffect(NPC target)
    {
        ParticleOrchestraHelper.SpawnOnHit(new TerraBladeParticleOrchestraType(), Projectile.owner, target, [new Color(0.5f, 0.2f, 0.8f, 0.6f), new Color(0.2f, 0.9f, 0.3f, 0.6f), new Color(0.1f, 1.4f, 0.5f, 0.6f)], DustID.GreenTorch, 20f);
    }
}
