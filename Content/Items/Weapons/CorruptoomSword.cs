using BiomeExpansion.Content.Projectiles;
using BiomeExpansion.Core.Projectiles;
using Terraria.DataStructures;

namespace BiomeExpansion.Content.Items.Weapons;

public class CorruptoomSword : ModItem
{
    private bool _isNextSwingUpwards;

    public override string Texture => TextureHelper.DynamicItemsTextures["CorruptoomSword"];

    public override void SetDefaults()
    {
        Item.width = 60;
        Item.height = 62;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.useTime = 34;
        Item.useAnimation = 34;
        Item.autoReuse = true;
        Item.DamageType = DamageClass.Melee;
        Item.damage = 50;
        Item.knockBack = 7.5f;
        Item.crit = 6;
        Item.shoot = ModContent.ProjectileType<CorruptoomSwordSwing>();
        Item.shootSpeed = 1f;
        // The projectile draws the sword and deals its damage.
        Item.noUseGraphic = true;
        Item.noMelee = true;
    }

    public override bool MeleePrefix() => true;

    public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
    {
        HeavySwordProjectile.Spawn(player, source, Item, velocity, type, damage, knockback, _isNextSwingUpwards);
        _isNextSwingUpwards = !_isNextSwingUpwards;
        return false;
    }
}
