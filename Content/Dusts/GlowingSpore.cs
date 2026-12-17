using System;

namespace BiomeExpansion.Content.Dusts;

/// <summary>
/// A glowing spore that fades in, drifts and fades out.
/// </summary>
public class GlowingSpore : ModDust
{
    private class SporeData
    {
        public int Age;
        public int Lifetime = Main.rand.Next(35, 60);
        public readonly float SwayOffset = Main.rand.NextFloat(MathHelper.TwoPi);
        public float Gravity;
        public bool IsBubble;
        public float Brightness = 0.65f;
    }

    public override string Texture => "BiomeExpansion/Assets/Effects/SporeDust";

    /// <summary>
    /// Spawns a short-lived spore that bursts out of something, for hits, deaths and weapon swings.
    /// </summary>
    public static void SpawnBurst(Vector2 position, int width, int height, Vector2 velocity, Color color, float scale = 1f)
    {
        Dust dust = Dust.NewDustDirect(position, width, height, ModContent.DustType<GlowingSpore>());
        dust.velocity = velocity + Main.rand.NextVector2Circular(1.6f, 1.6f);
        dust.color = color;
        dust.scale = scale * Main.rand.NextFloat(0.7f, 1.1f);
        if (dust.customData is SporeData data) data.Gravity = 0.02f;
    }

    /// <summary>
    /// Spawns a long-lived spore that floats through the air.
    /// </summary>
    public static void SpawnAmbient(Vector2 position, Vector2 velocity, Color color, float scale)
    {
        Dust dust = Dust.NewDustPerfect(position, ModContent.DustType<GlowingSpore>(), velocity);
        dust.color = color;
        dust.scale = scale;
        if (dust.customData is SporeData data) data.Lifetime = Main.rand.Next(160, 280);
    }

    /// <summary>
    /// Spawns a spore that rises through the water and fades once it reaches the surface.
    /// </summary>
    public static void SpawnBubble(Vector2 position, Color color, float scale)
    {
        Dust dust = Dust.NewDustPerfect(position, ModContent.DustType<GlowingSpore>(), new Vector2(0f, Main.rand.NextFloat(-0.5f, -0.2f)));
        dust.color = color;
        dust.scale = scale;
        if (dust.customData is not SporeData data) return;
        data.Lifetime = Main.rand.Next(160, 280);
        data.Gravity = -0.004f;
        data.IsBubble = true;
    }

    protected static void MakeDrop(Dust dust, float gravity, float brightness)
    {
        if (dust.customData is not SporeData data) return;
        data.Gravity = gravity;
        data.Brightness = brightness;
    }

    public override void OnSpawn(Dust dust)
    {
        dust.noGravity = true;
        dust.noLight = true;
        dust.frame = new Rectangle(0, Main.rand.Next(3) * 10, 8, 8);
        dust.customData = new SporeData();
    }

    public override bool Update(Dust dust)
    {
        if (dust.customData is not SporeData data || ++data.Age >= data.Lifetime)
        {
            dust.active = false;
            return false;
        }

        if (data.IsBubble && !Collision.WetCollision(dust.position - new Vector2(2f, 6f), 4, 4))
        {
            dust.velocity = Vector2.Zero;
            data.Gravity = 0f;
            data.Age = Math.Max(data.Age, data.Lifetime - 20);
        }

        dust.position += dust.velocity;
        dust.position.X += (float)Math.Sin(data.Age * 0.05f + data.SwayOffset) * 0.25f;
        dust.velocity *= 0.985f;
        dust.velocity.Y += data.Gravity;
        dust.rotation += dust.velocity.X * 0.05f;
        Lighting.AddLight(dust.position, dust.color.ToVector3() * 0.1f * dust.scale * GetOpacity(data) * data.Brightness);
        return false;
    }

    public override bool PreDraw(Dust dust)
    {
        if (dust.customData is not SporeData data) return false;
        float twinkle = 0.75f + 0.25f * (float)Math.Sin(data.Age * 0.16f + data.SwayOffset);
        float opacity = GetOpacity(data) * twinkle * data.Brightness;
        Vector2 position = dust.position - Main.screenPosition;
        Color coreColor = Color.Lerp(dust.color, Color.White, 0.45f);
        GlowHelper.DrawBloom(Main.spriteBatch, position, dust.color, 30f * dust.scale, opacity * 0.7f);
        float speed = Math.Min(dust.velocity.Length(), 4f);
        if (speed > 1f)
            GlowHelper.DrawStreak(Main.spriteBatch, position, dust.color, new Vector2(10f + speed * 9f, 8f) * dust.scale, dust.velocity.ToRotation(), opacity);
        Main.spriteBatch.Draw(Texture2D.Value, position, dust.frame, GlowHelper.Additive(coreColor, opacity), dust.rotation,
            dust.frame.Size() / 2f, dust.scale * 0.5f, SpriteEffects.None, 0f);
        return false;
    }

    private static float GetOpacity(SporeData data) => (float)Math.Sin(MathHelper.Pi * data.Age / data.Lifetime);
}
