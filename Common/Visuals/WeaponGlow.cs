using BiomeExpansion.Content.Dusts;
using BiomeExpansion.Content.Items.Weapons;
using Terraria.DataStructures;
using Terraria.GameContent;

namespace BiomeExpansion.Common.Visuals;

/// <summary>
/// Draws the glow masks of the mod's dropped items and makes its melee weapons leave spores behind.
/// </summary>
public class WeaponGlow : GlobalItem
{
    public const float MaskOpacity = 0.6f;

    public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.ModItem?.Mod is BiomeExpansion;

    public override bool PreDrawInWorld(Item item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
    {
        if (!GlowHelper.TryGetGlowMask(item.ModItem.Texture, out Texture2D glowMask) || !TryGetPalette(item.type, out Color core, out _)) return true;
        Vector2 position = GetWorldDrawPosition(item, glowMask);
        GlowHelper.DrawBloom(spriteBatch, position, core, 90f * scale, 0.15f * GlowHelper.Pulse(whoAmI));
        GlowHelper.DrawAura(spriteBatch, TextureAssets.Item[item.type].Value, position, core, rotation, scale, 0.1f);
        return true;
    }

    public override void PostDrawInWorld(Item item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, float rotation, float scale, int whoAmI)
    {
        if (!GlowHelper.TryGetGlowMask(item.ModItem.Texture, out Texture2D glowMask)) return;
        spriteBatch.Draw(glowMask, GetWorldDrawPosition(item, glowMask), null, Color.White * (GlowHelper.Pulse(whoAmI) * MaskOpacity), rotation, glowMask.Size() / 2f, scale, SpriteEffects.None, 0f);
    }

    public override void MeleeEffects(Item item, Player player, Rectangle hitbox)
    {
        if (Main.dedServ || !TryGetPalette(item.type, out Color core, out Color tip)) return;
        Color color = Main.rand.NextBool() ? core : tip;
        Lighting.AddLight(hitbox.Center.ToVector2(), color.ToVector3() * 0.2f);
        if (Main.rand.NextBool(8))
            GlowingSpore.SpawnBurst(hitbox.TopLeft(), hitbox.Width, hitbox.Height, new Vector2(player.direction * 1.5f, 0f), color);
    }

    /// <summary>
    /// Where the game centers a dropped item.
    /// </summary>
    private static Vector2 GetWorldDrawPosition(Item item, Texture2D texture)
    {
        return new Vector2(item.position.X + item.width / 2f, item.position.Y + item.height - texture.Height / 2f) - Main.screenPosition;
    }

    private static bool TryGetPalette(int type, out Color core, out Color tip)
    {
        if (type == ModContent.ItemType<CorruptoomSword>() || type == ModContent.ItemType<CorruptoomPickaxe>()
            || type == ModContent.ItemType<CorruptoomAxe>() || type == ModContent.ItemType<CorruptoomBow>())
        {
            (core, tip) = (InfectionPalette.CorruptionCore, InfectionPalette.CorruptionTip);
            return true;
        }

        (core, tip) = (InfectionPalette.CrimsonCore, InfectionPalette.CrimsonTip);
        return type == ModContent.ItemType<CrimsoomSword>() || type == ModContent.ItemType<CrimsoomPickaxe>()
            || type == ModContent.ItemType<CrimsoomAxe>() || type == ModContent.ItemType<CrimsoomBow>();
    }
}

/// <summary>
/// Draws the glow mask of the held item on top of it.
/// </summary>
public class HeldItemGlowLayer : PlayerDrawLayer
{
    public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.HeldItem);

    public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) => drawInfo.shadow == 0f && drawInfo.heldItem?.ModItem?.Mod is BiomeExpansion;

    protected override void Draw(ref PlayerDrawSet drawInfo)
    {
        Item item = drawInfo.heldItem;
        if (!GlowHelper.TryGetGlowMask(item.ModItem.Texture, out Texture2D glowMask)) return;
        // Repeating the game's own draw data keeps the glow aligned for every use style.
        Texture2D itemTexture = TextureAssets.Item[item.type].Value;
        int count = drawInfo.DrawDataCache.Count;
        for (int i = 0; i < count; i++)
        {
            DrawData drawData = drawInfo.DrawDataCache[i];
            if (drawData.texture != itemTexture) continue;
            drawData.texture = glowMask;
            drawData.color = Color.White * (GlowHelper.Pulse() * WeaponGlow.MaskOpacity);
            drawInfo.DrawDataCache.Add(drawData);
        }
    }
}
