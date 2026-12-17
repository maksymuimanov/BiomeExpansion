using BiomeExpansion.Content.Biomes;
using Terraria.GameContent;
using Terraria.Graphics.Effects;

namespace BiomeExpansion.Content.Skies;

public class CorruptionSky : CustomSky
{
    private bool _isActive;
    private float _intensity;

    public override void Update(GameTime gameTime)
    {
        if (Main.gameMenu || !Main.LocalPlayer.InModBiome<CorruptionInfectedMushroomSurfaceBiome>()) 
            _isActive = false;

        if (_isActive)
        {
            _intensity += 0.01f;
            if (_intensity > 1f)
            {
                _intensity = 1f;
            }
        }
        else
        {
            _intensity -= 0.01f;
            if (_intensity < 0f)
            {
                _intensity = 0f;
            }
        }
    }

    public override Color OnTileColor(Color inColor)
    {
        return Color.Lerp(inColor, new Color(50, 3, 74), _intensity * 0.5f);
    }

    public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
    {
        // The sky is drawn in depth slices from far to near; only the farthest one goes behind the background.
        if (_intensity > 0f && maxDepth == float.MaxValue)
        {
            Color skyColor = new Color(50, 3, 74);  // Corruption-like purple
            // Half transparent to keep the sun, moon and stars visible, and darkened at night with the vanilla sky.
            // Larger than the screen because the background is zoomed and shifted separately from it.
            Rectangle area = new Rectangle(-Main.screenWidth, -Main.screenHeight, Main.screenWidth * 3, Main.screenHeight * 3);
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, area, skyColor.MultiplyRGB(Main.ColorOfTheSkies) * (_intensity * 0.5f));
            // A glow rising from the horizon that slowly breathes and stays visible at night.
            Color glowColor = GlowHelper.Additive(InfectionPalette.CorruptionCore, _intensity * 0.25f * GlowHelper.Pulse(speed: 0.5f));
            int horizon = Main.screenHeight / 2;
            spriteBatch.Draw(GlowHelper.GradientTexture, new Rectangle(area.X, 0, area.Width, horizon), glowColor);
            spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(area.X, horizon, area.Width, area.Bottom - horizon), glowColor);
        }
    }

    public override float GetCloudAlpha()
    {
        return 1f - _intensity;
    }

    public override void Activate(Vector2 position, params object[] args)
    {
        _isActive = true;
    }

    public override void Deactivate(params object[] args)
    {
        _isActive = false;
    }

    public override bool IsActive()
    {
        return _isActive || _intensity > 0f;
    }

    public override void Reset()
    {
        _isActive = false;
        _intensity = 0f;
    }
}