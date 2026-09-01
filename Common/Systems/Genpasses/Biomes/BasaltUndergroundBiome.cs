
using Terraria;
using Terraria.ModLoader;
 
namespace Cryolith.Common.Systems.Genpasses.Biomes
{
    // The biome itself — only active while the player is physically inside
    // the (single, randomly-placed) Basalt structure's bounds, tracked by
    // BasaltAreaData and recorded by BasaltAreaPass during world gen.
    //
    // No custom background - vanilla's Underworld background is used as-is,
    // since ModUndergroundBackgroundStyle isn't consulted at true Underworld
    // height. Styling this biome will come from other effects instead
    // (music, particles, lighting, etc).
    public class BasaltUndergroundBiome : ModBiome
    {
        public override SceneEffectPriority Priority =>
            SceneEffectPriority.BiomeHigh;
 
        public override bool IsBiomeActive(Player player)
        {
            return BasaltAreaData.IsPlayerInside(player);
        }
    }
}
 