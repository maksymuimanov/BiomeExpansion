using System;
using System.IO;
using BiomeExpansion.Common.Visuals;
using BiomeExpansion.Content.Dusts;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.Graphics.CameraModifiers;

namespace BiomeExpansion.Core.Projectiles;

/// <summary>
/// A slow, wide sword swing: the blade is pulled back, whips around, then settles.
/// Swings alternate between downwards and upwards, and the blade stops for a moment when it hits something.
/// Spawn it with <see cref="Spawn"/> from <see cref="ModItem.Shoot"/>.
/// </summary>
public abstract class HeavySwordProjectile : ModProjectile
{
    private const float SwingHalfAngle = 2.05f;
    private const float SlashStart = 0.32f;
    private const float SlashEnd = 0.62f;
    private const float WindUp = 0.1f;
    private const float SizeMultiplier = 1.4f;
    private const float BladeThickness = 26f;
    private const int HitLagTime = 4;
    private const int GripInset = 9;
    private const float TrailTime = 0.14f;
    private const float TrailOpacity = 0.3f;

    private float _timer;
    private int _hitLag;
    private bool _hasHit;

    protected abstract string SwordTextureName { get; }
    protected abstract Color CoreColor { get; }
    protected abstract Color TipColor { get; }

    public override string Texture => TextureHelper.DynamicItemsTextures[SwordTextureName];

    private Player Owner => Main.player[Projectile.owner];
    private float Progress => _timer / Math.Max(Projectile.ai[1], 1f);
    private bool IsSlashing => Progress >= SlashStart && Progress <= SlashEnd + 0.05f;

    /// <summary>
    /// The direction the blade turns in: 1 for clockwise, -1 for counterclockwise.
    /// </summary>
    private int SwingDirection => (int)Projectile.ai[0] * (Projectile.velocity.X < 0f ? -1 : 1);

    /// <summary>
    /// The distance from the hand to the tip, which is about as far from its corner of the sprite as the grip is from the other.
    /// </summary>
    private float BladeLength => (TextureAssets.Projectile[Type].Value.Size().Length() - GripInset * 2f) * Projectile.scale;

    /// <summary>
    /// Starts a swing towards <paramref name="velocity"/> that lasts as long as the player's current item animation.
    /// </summary>
    /// <param name="isUpwards">Whether the blade starts low and goes up.</param>
    public static void Spawn(Player player, IEntitySource source, Item item, Vector2 velocity, int type, int damage, float knockback, bool isUpwards)
    {
        Projectile.NewProjectile(source, player.MountedCenter, velocity.SafeNormalize(Vector2.UnitX * player.direction), type, damage, knockback,
            player.whoAmI, isUpwards ? -1f : 1f, player.itemAnimationMax, player.GetAdjustedItemScale(item));
    }

    public override void SetDefaults()
    {
        Projectile.width = 20;
        Projectile.height = 20;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Melee;
        Projectile.penetrate = -1;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.ownerHitCheck = true;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = -1;
        // Drawn by the player, between the body and the front arm.
        Projectile.hide = true;
    }

    public override bool ShouldUpdatePosition() => false;

    public override bool? CanDamage() => IsSlashing ? null : false;

    public override bool? CanCutTiles() => IsSlashing ? null : false;

    public override void AI()
    {
        if (!Owner.active || Owner.dead || Owner.noItems || Owner.CCed)
        {
            Projectile.Kill();
            return;
        }

        if (_hitLag > 0)
        {
            _hitLag--;
        }
        else
        {
            float oldProgress = Progress;
            _timer++;
            if (oldProgress < SlashStart && Progress >= SlashStart)
                SoundEngine.PlaySound(SoundID.DD2_MonkStaffSwing with { Volume = 0.8f, Pitch = -0.15f, PitchVariance = 0.15f }, Projectile.Center);
        }

        if (Progress >= 1f)
        {
            Projectile.Kill();
            return;
        }

        HoldSword();
        if (!IsSlashing || _hitLag > 0) return;
        Vector2 tip = GetTip(Progress);
        Lighting.AddLight(tip, CoreColor.ToVector3() * 0.2f);
        if (!Main.dedServ && Main.rand.NextBool(4))
        {
            Vector2 velocity = GetAngle(Progress).ToRotationVector2().RotatedBy(MathHelper.PiOver2 * SwingDirection) * 2f;
            GlowingSpore.SpawnBurst(tip - new Vector2(6f), 12, 12, velocity, TipColor, 0.8f);
        }
    }

    private void HoldSword()
    {
        float angle = GetAngle(Progress);
        float armRotation = angle - MathHelper.PiOver2;
        Projectile.timeLeft = 2;
        Owner.ChangeDir(Projectile.velocity.X < 0f ? -1 : 1);
        Owner.heldProj = Projectile.whoAmI;
        Owner.SetDummyItemTime(Math.Max((int)(Projectile.ai[1] - _timer), 1));
        Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRotation);
        Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.ThreeQuarters, armRotation);

        Projectile.Center = Owner.GetFrontHandPosition(Player.CompositeArmStretchAmount.Full, armRotation);
        Projectile.rotation = angle;
        Projectile.scale = Projectile.ai[2] * SizeMultiplier * (1f + 0.1f * GetSlashSpeed(Progress));
    }

    /// <summary>
    /// The angle of the blade. Pulls back slowly, covers almost the whole arc during the slash, then drifts to a stop.
    /// </summary>
    private float GetAngle(float progress)
    {
        float swing;
        if (progress < SlashStart)
        {
            swing = -WindUp * MathF.Sin(progress / SlashStart * MathHelper.PiOver2);
        }
        else if (progress < SlashEnd)
        {
            float slash = (progress - SlashStart) / (SlashEnd - SlashStart);
            swing = MathHelper.Lerp(-WindUp, 1f, slash * slash * (3f - 2f * slash));
        }
        else
        {
            float settle = 1f - (progress - SlashEnd) / (1f - SlashEnd);
            swing = 1f + 0.05f * (1f - settle * settle);
        }

        return Projectile.velocity.ToRotation() + SwingDirection * MathHelper.Lerp(-SwingHalfAngle, SwingHalfAngle, swing);
    }

    /// <summary>
    /// How fast the blade is moving, from 0 to 1 in the middle of the slash.
    /// </summary>
    private static float GetSlashSpeed(float progress)
    {
        float slash = MathHelper.Clamp((progress - SlashStart) / (SlashEnd - SlashStart), 0f, 1f);
        return MathF.Sin(slash * MathHelper.Pi);
    }

    private Vector2 GetTip(float progress) => Projectile.Center + GetAngle(progress).ToRotationVector2() * BladeLength;

    public override bool? Colliding(Rectangle projHitbox, Rectangle targetHitbox)
    {
        // The blade turns a lot in a single tick, so the area between the last position and this one is checked too.
        const int steps = 4;
        float tick = 1f / Math.Max(Projectile.ai[1], 1f);
        for (int i = 0; i < steps; i++)
        {
            float collisionPoint = 0f;
            Vector2 tip = GetTip(Progress - tick * i / steps);
            if (Collision.CheckAABBvLineCollision(targetHitbox.TopLeft(), targetHitbox.Size(), Owner.MountedCenter, tip, BladeThickness, ref collisionPoint))
                return true;
        }

        return false;
    }

    public override void CutTiles()
    {
        DelegateMethods.tilecut_0 = TileCuttingContext.AttackProjectile;
        Utils.PlotTileLine(Projectile.Center, GetTip(Progress), BladeThickness, DelegateMethods.CutTiles);
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        modifiers.HitDirectionOverride = target.Center.X < Owner.Center.X ? -1 : 1;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (_hasHit) return;
        _hasHit = true;
        _hitLag = HitLagTime;
        Projectile.netUpdate = true;
        SpawnHitEffect(target);
        SoundEngine.PlaySound(SoundID.DD2_MonkStaffGroundImpact with { Volume = 0.45f, PitchVariance = 0.2f }, target.Center);
        Vector2 direction = GetAngle(Progress).ToRotationVector2().RotatedBy(MathHelper.PiOver2 * SwingDirection);
        Main.instance.CameraModifiers.Add(new PunchCameraModifier(target.Center, direction, 3.5f, 8f, 10, 800f, FullName));
    }

    /// <summary>
    /// Called for the first enemy hit by each swing.
    /// </summary>
    protected virtual void SpawnHitEffect(NPC target)
    {
    }

    public override void SendExtraAI(BinaryWriter writer)
    {
        writer.Write(_timer);
        writer.Write((byte)_hitLag);
    }

    public override void ReceiveExtraAI(BinaryReader reader)
    {
        _timer = reader.ReadSingle();
        _hitLag = reader.ReadByte();
    }

    public override bool PreDraw(ref Color lightColor)
    {
        Vector2 position = Projectile.Center - Main.screenPosition + new Vector2(0f, Owner.gfxOffY);
        DrawTrail(position);

        Texture2D texture = TextureAssets.Projectile[Type].Value;
        // The sprite points to the top right. It is mirrored for one direction so that the same edge always leads.
        bool isMirrored = SwingDirection < 0;
        float rotation = Projectile.rotation + (isMirrored ? MathHelper.PiOver4 * 3f : MathHelper.PiOver4);
        Vector2 origin = new Vector2(isMirrored ? texture.Width - GripInset : GripInset, texture.Height - GripInset);
        SpriteEffects effects = isMirrored ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        Main.EntitySpriteDraw(texture, position, null, lightColor, rotation, origin, Projectile.scale, effects);
        if (GlowHelper.TryGetGlowMask(Texture, out Texture2D glowMask))
            Main.EntitySpriteDraw(glowMask, position, null, Color.White * WeaponGlow.MaskOpacity, rotation, origin, Projectile.scale, effects);
        return false;
    }

    /// <summary>
    /// Fills the arc the blade has just passed through with overlapping wedges that fade towards its end.
    /// </summary>
    private void DrawTrail(Vector2 position)
    {
        float start = Math.Max(Progress - TrailTime, SlashStart);
        float end = Math.Min(Progress, SlashEnd);
        if (end <= start) return;

        Texture2D wedge = GlowHelper.SwingTrailTexture;
        float startAngle = GetAngle(start);
        float arc = GetAngle(end) - startAngle;
        int count = (int)(Math.Abs(arc) / GlowHelper.SwingTrailWedgeSpacing) + 1;
        Vector2 origin = new Vector2(0f, wedge.Height / 2f);
        float scale = BladeLength / wedge.Width;
        // Fades out as the blade settles.
        float opacity = TrailOpacity * MathHelper.Clamp((SlashEnd + TrailTime - Progress) / TrailTime, 0f, 1f);
        for (int i = 0; i < count; i++)
        {
            float closeness = (i + 1f) / count;
            Color color = GlowHelper.Additive(Color.Lerp(CoreColor, TipColor, closeness * closeness * 0.6f), opacity * closeness * closeness);
            Main.EntitySpriteDraw(wedge, position, null, color, startAngle + arc * closeness, origin, scale, SpriteEffects.None);
        }
    }
}
