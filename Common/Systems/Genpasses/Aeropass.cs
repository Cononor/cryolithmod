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
            int shiniesIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Spawn Point"));
            if (shiniesIndex != -1)
            {
                tasks.Insert(shiniesIndex + 1, new AeropassGenPass("World Gen Tutorial Ores (AeroOre)", 100f));
            }
        }
    }

    public class AeropassGenPass : GenPass
    {
        // How far (in tiles) an ore blob's center must be from the world
        // spawn point horizontally before it's allowed to place.
        private const int MinDistanceFromSpawn = 150;

        public AeropassGenPass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = AeropassSystem.AeropassMessage.Value;

            int attempts = (int)((Main.maxTilesX * Main.maxTilesY) * 5E-06);

            int minDepth = 10;
            int maxDepth = (int)GenVars.worldSurfaceLow + 20;
            int topHalfMaxDepth = minDepth + (maxDepth - minDepth) / 2;

            int quarterX = Main.maxTilesX / 4;
            int minX = quarterX;
            int maxX = Main.maxTilesX - quarterX;

            int aeroOreTileType = ModContent.TileType<AeroOre>();

            for (int k = 0; k < attempts; k++)
            {
                int centerX = WorldGen.genRand.Next(minX, maxX);

                // Skip anything too close to the spawn point horizontally
                if (Math.Abs(centerX - Main.spawnTileX) < MinDistanceFromSpawn)
                    continue;

                int centerY = WorldGen.genRand.Next(minDepth, topHalfMaxDepth);

                int radius = WorldGen.genRand.Next(3, 8);

                for (int x = centerX - radius; x <= centerX + radius; x++)
                {
                    for (int y = centerY - radius; y <= centerY + radius; y++)
                    {
                        if (WorldGen.InWorld(x, y))
                        {
                            if ((x - centerX) * (x - centerX) + (y - centerY) * (y - centerY) <= radius * radius)
                            {
                                Tile tile = Main.tile[x, y];

                                tile.ClearEverything();
                                tile.HasTile = true;
                                tile.TileType = (ushort)aeroOreTileType;

                                WorldGen.SquareTileFrame(x, y, true);
                            }
                        }
                    }
                }
            }
        }
    }
}