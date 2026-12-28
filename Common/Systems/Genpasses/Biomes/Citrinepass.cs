using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using System.Collections.Generic;
using Terraria.WorldBuilding;
using Terraria.IO;
using Terraria.Localization;
using Cryolith.Content.Tiles.Citrine;

namespace Cryolith.Systems.Genpasses
{
    public class CitrineOrePassSystem : ModSystem
    {
        public static LocalizedText CitrineOreMessage { get; private set; }

        public override void SetStaticDefaults()
        {
            CitrineOreMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(CitrineOreMessage)}"));
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            string insertAfterPassName = "Full Desert";

            int insertIndex = tasks.FindIndex(genpass => genpass.Name.Equals(insertAfterPassName));
            if (insertIndex != -1)
            {
                tasks.Insert(insertIndex + 1, new CitrineOreGenPass("Mining Out Citrine Veins", 100f));
            }
        }
    }

    public class CitrineOreGenPass : GenPass
    {
        public CitrineOreGenPass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = CitrineOrePassSystem.CitrineOreMessage.Value;

            const double densityMultiplier = 1.1;

            int minX = 50;
            int maxX = Main.maxTilesX - 50;

            int minDepth = (int)Main.rockLayer;
            int maxDepth = Main.maxTilesY - 200;

            long searchArea = (long)(maxX - minX) * (maxDepth - minDepth);
            int attempts = (int)((searchArea / 500.0) * densityMultiplier);

            int minRadius = 2;
            int maxRadius = 5;

            ushort oreTileType = (ushort)ModContent.TileType<CitrineOre>();

            for (int k = 0; k < attempts; k++)
            {
                int centerX = WorldGen.genRand.Next(minX, maxX);
                int centerY = WorldGen.genRand.Next(minDepth, maxDepth);

                Tile centerTile = Main.tile[centerX, centerY];
                if (centerTile == null || !centerTile.HasTile)
                    continue;

                if (centerTile.TileType != TileID.Sandstone
                    && centerTile.TileType != TileID.HardenedSand)
                    continue;

                int radius = WorldGen.genRand.Next(minRadius, maxRadius + 1);

                for (int x = centerX - radius; x <= centerX + radius; x++)
                {
                    for (int y = centerY - radius; y <= centerY + radius; y++)
                    {
                        if (!WorldGen.InWorld(x, y))
                            continue;

                        if ((x - centerX) * (x - centerX) + (y - centerY) * (y - centerY) <= radius * radius)
                        {
                            Tile tile = Main.tile[x, y];

                            if (tile.HasTile && (tile.TileType == TileID.Sandstone || tile.TileType == TileID.HardenedSand))
                            {
                                tile.ResetToType(oreTileType);
                                WorldGen.SquareTileFrame(x, y, true);
                            }
                        }
                    }
                }
            }
        }
    }
}
