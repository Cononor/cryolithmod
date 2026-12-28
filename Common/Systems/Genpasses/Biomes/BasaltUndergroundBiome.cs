using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Cryolith.Common.Systems.Genpasses.Biomes
{
    public class BasaltUndergroundBiome : ModBiome
    {
        public override SceneEffectPriority Priority => SceneEffectPriority.BiomeHigh;

        public override LocalizedText DisplayName => this.GetLocalization("ScorchedOutcrop", () => "Scorched Outcrop");

    // add a 30x30 icon
        public override string BestiaryIcon => "Cryolith/Common/Systems/Genpasses/Biomes/BasaltUndergroundBiome_Icon";
        public override Color? BackgroundColor => new Color(61, 16, 7);

        public override bool IsBiomeActive(Player player)
        {
            return BasaltAreaData.IsPlayerInside(player);
        }
    }
}
