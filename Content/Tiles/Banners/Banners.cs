using BiomeExpansion.Content.NPCs.Enemies;
using BiomeExpansion.Content.Tiles.Biome;
using Terraria.ObjectData;

namespace BiomeExpansion.Content.Tiles.Banners;

public class Banners : ModTile
{
    public override string Texture => TextureHelper.DynamicTilesTextures["Banners"];

    public override void SetStaticDefaults()
    {
        TileHelper.SetBanner(this);
        TileObjectData.addTile(Type);
        HitSound = SoundID.Dig;
        DustType = -1;
        AddMapEntry(Color.DarkCyan);
    }

    public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
    {
        Tile tile = Main.tile[i, j];
        TileObjectData data = TileObjectData.GetTileData(tile);
        int topLeftX = i - tile.TileFrameX / 18 % data.Width;
        int topLeftY = j - tile.TileFrameY / 18 % data.Height;
        if (WorldGen.IsBelowANonHammeredPlatform(topLeftX, topLeftY))
            offsetY -= 8;
    }

    public override void NearbyEffects(int i, int j, bool closer)
    {
        if (!closer) return;
        Player player = Main.LocalPlayer;
        if (player is null || !player.active || player.dead) return;
        int style = Main.tile[i, j].TileFrameX / 18;
        int npc = GetBannerNPC(style);
        if (npc != -1)
        {
            Main.SceneMetrics.NPCBannerBuff[npc] = true;
            int variantNPC = GetBannerVariantNPC(style);
            if (variantNPC != -1) Main.SceneMetrics.NPCBannerBuff[variantNPC] = true;
            Main.SceneMetrics.hasBanner = true;
        }
    }

    public static int GetBannerNPC(int style) => style switch
    {
        0 => ModContent.NPCType<FearClot>(),
        1 => ModContent.NPCType<CorruptionInfectedSlime>(),
        2 => ModContent.NPCType<CrimsonInfectedSlime>(),
        3 => ModContent.NPCType<TerrorGhost>(),
        4 => ModContent.NPCType<CorruptionInfectedEye>(),
        5 => ModContent.NPCType<CrimsonInfectedEye>(),
        6 => ModContent.NPCType<CorruptionInfectedDiggerHead>(),
        7 => ModContent.NPCType<CrimsonInfectedDiggerHead>(),
        8 => ModContent.NPCType<WeakFearClot>(),
        9 => ModContent.NPCType<SmallTerrorGhost>(),
        10 => ModContent.NPCType<CorruptionInfectedSmallDiggerHead>(),
        11 => ModContent.NPCType<CrimsonInfectedSmallDiggerHead>(),
        12 => ModContent.NPCType<CorruptionInfectedAnglerFish>(),
        13 => ModContent.NPCType<CrimsonInfectedAnglerFish>(),
        14 => ModContent.NPCType<InfectedAnglerFishSkeleton>(),
        15 => ModContent.NPCType<CorruptionInfectedBeetle>(),
        16 => ModContent.NPCType<CrimsonInfectedBeetle>(),
        _ => -1
    };

    /// <summary>
    /// Gets the weaker variant of the enemy that its banner also works against, or -1 if there is none.
    /// </summary>
    public static int GetBannerVariantNPC(int style) => style switch
    {
        0 => ModContent.NPCType<WeakFearClot>(),
        3 => ModContent.NPCType<SmallTerrorGhost>(),
        6 => ModContent.NPCType<CorruptionInfectedSmallDiggerHead>(),
        7 => ModContent.NPCType<CrimsonInfectedSmallDiggerHead>(),
        _ => -1
    };
}
