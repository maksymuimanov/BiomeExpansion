using System;
using System.Collections.Generic;
using ReLogic.Content;

namespace BiomeExpansion.Helpers;

public static class GlowHelper
{
    private static readonly Dictionary<string, Asset<Texture2D>> GlowMasks = [];
    private static Asset<Texture2D> _bloomTexture;
    private static Asset<Texture2D> _gradientTexture;
    private static Asset<Texture2D> _swingTrailTexture;

    private static Texture2D BloomTexture =>
        (_bloomTexture ??= ModContent.Request<Texture2D>("BiomeExpansion/Assets/Effects/BloomCircle", AssetRequestMode.ImmediateLoad)).Value;

    /// <summary>
    /// A vertical gradient that gets brighter towards the bottom.
    /// </summary>
    public static Texture2D GradientTexture =>
        (_gradientTexture ??= ModContent.Request<Texture2D>("BiomeExpansion/Assets/Effects/SkyGradient", AssetRequestMode.ImmediateLoad)).Value;

    /// <summary>
    /// The angle between neighboring <see cref="SwingTrailTexture"/> wedges at which they blend into an even arc.
    /// </summary>
    public const float SwingTrailWedgeSpacing = 0.1f;

    /// <summary>
    /// A thin wedge of light that points to the right, with its center on the left edge.
    /// </summary>
    public static Texture2D SwingTrailTexture =>
        (_swingTrailTexture ??= ModContent.Request<Texture2D>("BiomeExpansion/Assets/Effects/SwingTrail", AssetRequestMode.ImmediateLoad)).Value;

    /// <summary>
    /// Finds the "<paramref name="texturePath"/>Glow" texture.
    /// </summary>
    /// <returns><see langword="false"/> if the texture has no glow mask.</returns>
    public static bool TryGetGlowMask(string texturePath, out Texture2D glowMask)
    {
        if (!GlowMasks.TryGetValue(texturePath, out Asset<Texture2D> asset))
        {
            string glowPath = $"{texturePath}Glow";
            asset = ModContent.HasAsset(glowPath) ? ModContent.Request<Texture2D>(glowPath, AssetRequestMode.ImmediateLoad) : null;
            GlowMasks[texturePath] = asset;
        }

        glowMask = asset?.Value;
        return glowMask != null;
    }

    public static void Unload()
    {
        GlowMasks.Clear();
        _bloomTexture = null;
        _gradientTexture = null;
        _swingTrailTexture = null;
    }

    /// <summary>
    /// Slowly oscillates between <paramref name="minimum"/> and 1.
    /// Pass a different <paramref name="offset"/> per object to keep them out of sync.
    /// </summary>
    public static float Pulse(float offset = 0f, float speed = 1.6f, float minimum = 0.65f)
    {
        return MathHelper.Lerp(minimum, 1f, (float)Math.Sin(Main.GlobalTimeWrappedHourly * speed + offset) * 0.5f + 0.5f);
    }

    /// <summary>
    /// Turns a color into one that adds light to what is behind it. The game draws with premultiplied alpha,
    /// so a color without alpha is additive and needs no separate sprite batch.
    /// </summary>
    public static Color Additive(Color color, float opacity = 1f)
    {
        return new Color(color.R, color.G, color.B, 0) * opacity;
    }

    /// <summary>
    /// Draws a soft round glow in three layers: a wide deep halo, a saturated body and a small hot core.
    /// </summary>
    /// <param name="spriteBatch">The SpriteBatch to draw with.</param>
    /// <param name="screenCenter">The center of the glow on the screen.</param>
    /// <param name="color">The color of the glow.</param>
    /// <param name="diameter">The size of the halo in pixels.</param>
    /// <param name="opacity">The strength of the glow.</param>
    public static void DrawBloom(SpriteBatch spriteBatch, Vector2 screenCenter, Color color, float diameter, float opacity = 1f)
    {
        Texture2D bloom = BloomTexture;
        Vector2 origin = bloom.Size() / 2f;
        float scale = diameter / bloom.Width;
        spriteBatch.Draw(bloom, screenCenter, null, Additive(color, opacity * 0.55f), 0f, origin, scale, SpriteEffects.None, 0f);
        spriteBatch.Draw(bloom, screenCenter, null, Additive(color, opacity * 0.6f), 0f, origin, scale * 0.55f, SpriteEffects.None, 0f);
        spriteBatch.Draw(bloom, screenCenter, null, Additive(Color.Lerp(color, Color.White, 0.6f), opacity * 0.4f), 0f, origin, scale * 0.22f, SpriteEffects.None, 0f);
    }

    /// <summary>
    /// Draws a soft streak of light, stretched along its <paramref name="rotation"/>.
    /// </summary>
    public static void DrawStreak(SpriteBatch spriteBatch, Vector2 screenCenter, Color color, Vector2 size, float rotation, float opacity = 1f)
    {
        Texture2D bloom = BloomTexture;
        Vector2 origin = bloom.Size() / 2f;
        Vector2 scale = size / bloom.Size();
        spriteBatch.Draw(bloom, screenCenter, null, Additive(color, opacity), rotation, origin, scale, SpriteEffects.None, 0f);
        spriteBatch.Draw(bloom, screenCenter, null, Additive(Color.Lerp(color, Color.White, 0.6f), opacity), rotation, origin, scale * new Vector2(0.7f, 0.5f), SpriteEffects.None, 0f);
    }

    /// <summary>
    /// Draws a breathing outline of light around a sprite. Call it before the sprite itself is drawn.
    /// </summary>
    public static void DrawAura(SpriteBatch spriteBatch, Texture2D texture, Vector2 screenCenter, Color color, float rotation, float scale, float opacity = 1f)
    {
        const int copies = 8;
        float radius = 2f + 2f * Pulse(minimum: 0f);
        for (int i = 0; i < copies; i++)
        {
            Vector2 offset = (MathHelper.TwoPi * i / copies + Main.GlobalTimeWrappedHourly * 0.8f).ToRotationVector2() * radius;
            spriteBatch.Draw(texture, screenCenter + offset, null, Additive(color, opacity), rotation, texture.Size() / 2f, scale, SpriteEffects.None, 0f);
        }
    }
}
