using BiomeExpansion.Common.PlayerCalls;

namespace BiomeExpansion.Content.Buffs
{
    public class CorruptionSpawnrateDebuffTier2 : ModBuff
    {
        public override string Texture => TextureHelper.DynamicBuffsTextures["CorruptionSpawnrateDebuffTier2"];

        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.GetModPlayer<BuffedPlayer>().spawnRateIncrease2 = true;
        }
    }
}
