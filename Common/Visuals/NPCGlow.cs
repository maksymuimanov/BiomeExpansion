using System.Collections.Generic;
using BiomeExpansion.Content.Dusts;
using BiomeExpansion.Content.NPCs.Critters;
using BiomeExpansion.Content.NPCs.Enemies;
using Terraria.GameContent;

namespace BiomeExpansion.Common.Visuals;

/// <summary>
/// Draws the glow masks, blooms, auras and afterimages of the mod's NPCs and makes them emit light and spores.
/// </summary>
public class NPCGlow : GlobalNPC
{
    /// <param name="Color">The color of the light, bloom and spores.</param>
    /// <param name="Light">The strength of the emitted light. 0 for NPCs that emit light in their own AI.</param>
    /// <param name="Bloom">The opacity of the bloom behind the NPC.</param>
    /// <param name="IsSpectral">Whether the whole NPC glows, surrounded by an aura and followed by afterimages.</param>
    private readonly record struct Glow(Color Color, float Light, float Bloom, bool IsSpectral = false);

    private const int TrailLength = 5;
    private const int AuraCopies = 4;
    private const float MaskOpacity = 0.6f;
    private static readonly Dictionary<int, Glow> Glows = [];

    public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.ModNPC?.Mod is BiomeExpansion;

    public override void SetStaticDefaults()
    {
        Glows.Clear();
        AddTipPair<CorruptionInfectedButterfly, CrimsonInfectedButterfly>(0.15f, 0f);
        AddTipPair<CorruptionInfectedCaterpillar, CrimsonInfectedCaterpillar>(0f, 0f);
        AddTipPair<CorruptionInfectedDragonfly, CrimsonInfectedDragonfly>(0.1f, 0f);
        AddTipPair<CorruptionInfectedFairy, CrimsonInfectedFairy>(0.3f, 0.3f);
        AddTipPair<CorruptionInfectedGrasshopper, CrimsonInfectedGrasshopper>(0f, 0f);
        AddTipPair<CorruptionInfectedLadybug, CrimsonInfectedLadybug>(0f, 0f);
        AddTipPair<CorruptionInfectedStagBeetle, CrimsonInfectedStagBeetle>(0f, 0f);
        AddTipPair<CorruptionInfectedAnglerFish, CrimsonInfectedAnglerFish>(0.25f, 0f);
        AddTipPair<CorruptionInfectedEye, CrimsonInfectedEye>(0.1f, 0f);

        AddCorePair<CorruptionInfectedSnail, CrimsonInfectedSnail>(0f, 0f);
        AddCorePair<CorruptionInfectedBeetle, CrimsonInfectedBeetle>(0f, 0f);
        AddCorePair<CorruptionInfectedCrab, CrimsonInfectedCrab>(0f, 0f);
        AddCorePair<CorruptionInfectedSlime, CrimsonInfectedSlime>(0.15f, 0.15f);
        AddCorePair<CorruptionInfectedDiggerHead, CrimsonInfectedDiggerHead>(0.1f, 0f);
        AddCorePair<CorruptionInfectedDiggerBody, CrimsonInfectedDiggerBody>(0f, 0f);
        AddCorePair<CorruptionInfectedDiggerTail, CrimsonInfectedDiggerTail>(0f, 0f);
        AddCorePair<CorruptionInfectedSmallDiggerHead, CrimsonInfectedSmallDiggerHead>(0.1f, 0f);
        AddCorePair<CorruptionInfectedSmallDiggerBody, CrimsonInfectedSmallDiggerBody>(0f, 0f);
        AddCorePair<CorruptionInfectedSmallDiggerTail, CrimsonInfectedSmallDiggerTail>(0f, 0f);

        Add<FearClot>(new Glow(InfectionPalette.Fear, 0f, 0.25f));
        Add<WeakFearClot>(new Glow(InfectionPalette.Fear, 0f, 0.15f));
        Add<TerrorGhost>(new Glow(InfectionPalette.Terror, 0f, 0.25f, true));
        Add<SmallTerrorGhost>(new Glow(InfectionPalette.Terror, 0f, 0.2f, true));
        Add<TerrorGhostHand>(new Glow(InfectionPalette.Terror, 0f, 0.15f, true));
    }

    private static void AddTipPair<TCorruption, TCrimson>(float light, float bloom) where TCorruption : ModNPC where TCrimson : ModNPC
    {
        Add<TCorruption>(new Glow(InfectionPalette.CorruptionTip, light, bloom));
        Add<TCrimson>(new Glow(InfectionPalette.CrimsonTip, light, bloom));
    }

    private static void AddCorePair<TCorruption, TCrimson>(float light, float bloom) where TCorruption : ModNPC where TCrimson : ModNPC
    {
        Add<TCorruption>(new Glow(InfectionPalette.CorruptionCore, light, bloom));
        Add<TCrimson>(new Glow(InfectionPalette.CrimsonCore, light, bloom));
    }

    private static void Add<T>(Glow glow) where T : ModNPC
    {
        int type = ModContent.NPCType<T>();
        Glows[type] = glow;
        if (!glow.IsSpectral) return;
        NPCID.Sets.TrailCacheLength[type] = TrailLength;
        NPCID.Sets.TrailingMode[type] = 3;
    }

    public override void PostAI(NPC npc)
    {
        if (Main.dedServ || !Glows.TryGetValue(npc.type, out Glow glow)) return;
        if (glow.Light > 0f)
            Lighting.AddLight(npc.Center, glow.Color.ToVector3() * glow.Light * GlowHelper.Pulse(npc.whoAmI));
        if (glow.IsSpectral && Main.rand.NextBool(25))
            GlowingSpore.SpawnBurst(npc.position, npc.width, npc.height, new Vector2(0f, -0.8f), glow.Color, 0.8f);
    }

    public override void HitEffect(NPC npc, NPC.HitInfo hit)
    {
        if (Main.dedServ || !Glows.TryGetValue(npc.type, out Glow glow)) return;
        int count = npc.life > 0 ? Main.rand.Next(2) : npc.CountsAsACritter ? 2 : 6;
        for (int i = 0; i < count; i++)
            GlowingSpore.SpawnBurst(npc.position, npc.width, npc.height, new Vector2(hit.HitDirection, -0.5f), glow.Color);
    }

    public override bool PreDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        if (!Glows.TryGetValue(npc.type, out Glow glow)) return true;
        float pulse = GlowHelper.Pulse(npc.whoAmI);
        if (glow.Bloom > 0f)
        {
            Vector2 center = npc.Center - screenPos + new Vector2(0f, npc.gfxOffY);
            float diameter = MathHelper.Max(npc.width, npc.height) * npc.scale * 2.6f;
            GlowHelper.DrawBloom(spriteBatch, center, glow.Color, diameter, glow.Bloom * pulse * npc.Opacity);
        }

        if (glow.IsSpectral) DrawAfterimagesAndAura(npc, spriteBatch, screenPos, glow.Color, pulse);
        return true;
    }

    public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
    {
        if (!Glows.TryGetValue(npc.type, out Glow glow)) return;
        if (glow.IsSpectral)
            Draw(npc, spriteBatch, TextureAssets.Npc[npc.type].Value, screenPos, npc.rotation, Color.White * 0.5f * npc.Opacity);
        else if (GlowHelper.TryGetGlowMask(npc.ModNPC.Texture, out Texture2D glowMask))
            Draw(npc, spriteBatch, glowMask, screenPos, npc.rotation, Color.White * (GlowHelper.Pulse(npc.whoAmI) * MaskOpacity * npc.Opacity));
    }

    private static void DrawAfterimagesAndAura(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos, Color color, float pulse)
    {
        Texture2D texture = TextureAssets.Npc[npc.type].Value;
        if (!npc.IsABestiaryIconDummy)
        {
            for (int i = npc.oldPos.Length - 1; i > 0; i--)
            {
                if (npc.oldPos[i] == Vector2.Zero) continue;
                float fade = 1f - i / (float)npc.oldPos.Length;
                Vector2 oldScreenPos = screenPos + npc.position - npc.oldPos[i];
                Draw(npc, spriteBatch, texture, oldScreenPos, npc.oldRot[i], GlowHelper.Additive(color, fade * 0.2f * npc.Opacity));
            }
        }

        float radius = 2f + 2f * pulse;
        for (int i = 0; i < AuraCopies; i++)
        {
            Vector2 offset = (MathHelper.TwoPi * i / AuraCopies + Main.GlobalTimeWrappedHourly).ToRotationVector2() * radius;
            Draw(npc, spriteBatch, texture, screenPos - offset, npc.rotation, GlowHelper.Additive(color, 0.15f * npc.Opacity));
        }
    }

    /// <summary>
    /// Draws the texture exactly where the game draws the NPC itself.
    /// </summary>
    private static void Draw(NPC npc, SpriteBatch spriteBatch, Texture2D texture, Vector2 screenPos, float rotation, Color color)
    {
        Vector2 origin = npc.frame.Size() / 2f;
        Vector2 position = new Vector2(
            npc.position.X + npc.width / 2f,
            npc.position.Y + npc.height - npc.frame.Height * npc.scale + 4f + origin.Y * npc.scale
                + Main.NPCAddHeight(npc) + npc.ModNPC.DrawOffsetY + npc.gfxOffY);
        SpriteEffects effects = npc.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        spriteBatch.Draw(texture, position - screenPos, npc.frame, color, rotation, origin, npc.scale, effects, 0f);
    }
}
