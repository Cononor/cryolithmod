using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.GameContent.Generation;
using System.Collections.Generic;
using Terraria.WorldBuilding;
using Terraria.IO;
using Terraria.Localization;
using Cryolith.Content.Tiles.Aero;
using System;

namespace Cryolith.Systems.Genpasses
{
    public class AeropassSystem : ModSystem
    {
        public static LocalizedText AeropassMessage { get; private set; }

        public override void SetStaticDefaults()
        {
            AeropassMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(AeropassMessage)}"));
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int shiniesIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Shinies"));
            if (shiniesIndex != -1)
            {
                tasks.Insert(shiniesIndex + 1, new AeropassGenPass("World Gen Tutorial Ores (AeroOre)", 100f));
            }
        }
    }

    public class AeropassGenPass : GenPass
    {
        public AeropassGenPass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = Cryolith.Systems.Genpasses.AeropassSystem.AeropassMessage.Value;

            int attempts = (int)((Main.maxTilesX * Main.maxTilesY) * 5E-06); 

            int minDepth = 10; // Slightly below absolute top bounds to prevent clipping out of bounds
            int maxDepth = (int)GenVars.worldSurfaceLow + 20; 

            int aeroOreTileType = ModContent.TileType<AeroOre>();

            for (int k = 0; k < attempts; k++)
            {
                int centerX = WorldGen.genRand.Next(50, Main.maxTilesX - 50); // Keep away from ocean map borders
                int centerY = WorldGen.genRand.Next(minDepth, maxDepth);

                // Set a random radius for the pure ore island blob (e.g., between 3 and 7 blocks wide radius)
                int radius = WorldGen.genRand.Next(3, 8);

                // Custom circular blob loop to force 100% ore tiles and bypass vanilla biome filling
                for (int x = centerX - radius; x <= centerX + radius; x++)
                {
                    for (int y = centerY - radius; y <= centerY + radius; y++)
                    {
                        // Check if coordinate is within the boundaries of the world map array
                        if (WorldGen.InWorld(x, y))
                        {
                            // Equation to shape it like a natural round blob instead of a strict square box
                            if ((x - centerX) * (x - centerX) + (y - centerY) * (y - centerY) <= radius * radius)
                            {
                                Tile tile = Main.tile[x, y];
                                
                                // Place the ore block cleanly
                                tile.ClearEverything(); // Wipe air or underlying biome blocks completely
                                tile.HasTile = true;
                                tile.TileType = (ushort)aeroOreTileType;
                                
                                // Frame the tiles so they merge and texture cleanly with neighbors
                                WorldGen.SquareTileFrame(x, y, true);
                            }
                        }
                    }
                }
            }
        }
    }
}
