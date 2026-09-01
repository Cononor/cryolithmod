using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.GameContent.Generation;
using System.Collections.Generic;
using Terraria.WorldBuilding;
using Terraria.IO;
using Terraria.Localization;
using System;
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
            // Insert after "Full Desert" (not "Shinies") since this ore is
            // desert-restricted - the desert terrain needs to exist first,
            // same reasoning as ScarabShrine.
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

            const double densityMultiplier = 5E-1;
            int attempts = 5000;

            int minX = 50;
            int maxX = Main.maxTilesX - 50;

            // CAVERN LAYER ONLY: Main.rockLayer is the boundary where
            // caverns begin, and Main.maxTilesY - 200 keeps it clear of the
            // underworld/lava near the very bottom.
            int minDepth = (int)Main.rockLayer;
            int maxDepth = Main.maxTilesY - 200;

            int minRadius = 2;
            int maxRadius = 3;

            int oreTileType = ModContent.TileType<CitrineOre>();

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

                            tile.ClearEverything();
                            tile.HasTile = true;
                            tile.TileType = (ushort)oreTileType;

                            WorldGen.SquareTileFrame(x, y, true);
                        }
                    }
                }
            }
        }
    }
}