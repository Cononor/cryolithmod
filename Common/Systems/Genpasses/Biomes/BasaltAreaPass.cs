using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Terraria.IO;
using Terraria.GameContent.Generation;
using Cryolith.Content.Tiles.Basalt.BasaltBlock;

namespace Cryolith.Common.Systems.Genpasses.Biomes;

// tell tml to add this genpass
public class BasaltAreaSystem : ModSystem
{
    public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
    {
        int index = tasks.FindIndex(genPass => genPass.Name == "Hellforge");

        if (index != -1)
        {
            tasks.Insert(index + 1, new BasaltAreaPass());
        }
    }
} 


// actuall generation

public class BasaltAreaPass : GenPass
{
    public BasaltAreaPass() : base("Basalt Delta Setup", 20f) { }

    protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration) // gen loop starts
    {
        progress.Message = "Stacking Basalt Pillars";

        // small world 
        int boxCount = 1;
        int boxWidth = 250;
        int MinIsle = 19;
        int MaxIsle = 25;
        int pillarQuota = 15;

        // large worlds
        if (Main.maxTilesX >= 8400)
        {
            boxWidth = 500;
            MinIsle = 45;
            MaxIsle = 57;
            pillarQuota = 40;
        }

        // medium worlds
        else if (Main.maxTilesX >= 6400)
        {
            boxWidth = 360;
            MinIsle = 32;
            MaxIsle = 43;
            pillarQuota = 25;
        }

        int minX = 700;  // this and line 43 prevent these biomes from psawing in ash forests
        int maxX = (int)(Main.maxTilesX - 700 - boxWidth);
        
        for (int i = 0; i < boxCount; i++)
        {
            int randomX = WorldGen.genRand.Next(minX, maxX);
            int topY = (int)Main.maxTilesY - 180;
            int boxHeight = 150;
            int IsleCount = WorldGen.genRand.Next(MinIsle, MaxIsle + 1);
            
            // clearout add lava and smooth
            for (int x = randomX; x < randomX + boxWidth; x++)
            {
                for (int y = topY; y < topY + boxHeight; y++)
                {
                    int distanceFromLeft = x - randomX;
                    int distanceFromRight = (randomX + boxWidth) - x;

                    if (distanceFromLeft < 15 || distanceFromRight < 15)
                    {
                        int closestEdge = System.Math.Min(distanceFromLeft, distanceFromRight);

                        if (WorldGen.genRand.Next(15) > closestEdge)
                        {
                            continue; 
                        }
                    }

                    Main.tile[x, y].ClearTile(); 
                    Main.tile[x, y].WallType = 0;

                    if (y >= topY + 55) 
                    {
                        WorldGen.PlaceLiquid(x, y, (byte)LiquidID.Lava, (byte)255);
                    } 
                }
            }

            // add blobs
            for (int b = 0; b < IsleCount; b++)
            {   
                int blobX = WorldGen.genRand.Next(randomX, randomX + boxWidth);
                int blobY = WorldGen.genRand.Next(topY, topY + 54);

                // roll for random bursh size / intensity
                double randomStrength = (double)WorldGen.genRand.Next(6, 14); 
                int randomSteps = WorldGen.genRand.Next(6, 15);

                WorldGen.TileRunner(blobX, blobY, randomStrength, randomSteps, ModContent.TileType<BasaltBlockTile>(), addTile: true, overRide: true); 
            }

            // deform and add connection walls
            for (int x = randomX; x < randomX + boxWidth; x++)
            {
                for (int y = topY; y < topY + boxHeight; y++)
                {
                    if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == ModContent.TileType<BasaltBlockTile>())
                    {   
                        int deformDepth = WorldGen.genRand.Next(1, 5); 

                        for (int w = 1; w <= deformDepth; w++)
                        {
                            int targetY = y + w;

                            if (targetY < topY + boxHeight)
                            {
                                if (!Main.tile[x, targetY].HasTile)
                                {
                                    WorldGen.PlaceWall(x, targetY, WallID.Stone, mute: true);
                                }           
                            }
                        }
                    }
                }
            }

            // make collums
            List<int> placedPillarX = new List<int>();

            while (placedPillarX.Count < 15)
            {
                int pillarX = WorldGen.genRand.Next(randomX, randomX + boxWidth - 2);

                bool isSpotTooClose = false;
                foreach (int existingX in placedPillarX)
                {
                    if (System.Math.Abs(pillarX - existingX) < 8)
                    {
                        isSpotTooClose = true;
                        break;
                    }
                }

                if (isSpotTooClose)
                {
                    continue;
                }

                bool pillarSpawnedSuccess = false;

                for (int y = topY; y < topY + boxHeight; y++)
                {
                    if (Main.tile[pillarX, y].HasTile && Main.tile[pillarX, y].TileType == ModContent.TileType<BasaltBlockTile>())
                    {
                        int anchorY = y + 2; 

                        for (int targetY = anchorY; targetY < topY + boxHeight; targetY++)
                        {
                            if (!Main.tile[pillarX, targetY].HasTile)
                            {
                                WorldGen.PlaceWall(pillarX, targetY, WallID.Stone, mute: true);
                            }
                        }
   
                        pillarSpawnedSuccess = true;
                        break; 
                    }
                }

                if (pillarSpawnedSuccess)
                {
                    placedPillarX.Add(pillarX);
                }
                else
                {
                    placedPillarX.Add(pillarX);
                }
            }
            
            // ash tops 
            for (int x = randomX; x < randomX + boxWidth; x++)
            {
                for (int y = topY + 1; y < topY + boxHeight; y++)
                {
                    if (Main.tile[x, y].HasTile && Main.tile[x, y].TileType == ModContent.TileType<BasaltBlockTile>() && !Main.tile[x, y - 1].HasTile)
                    {
                        int ashDepth = WorldGen.genRand.Next(2, 4); // 4 becuase it cant go all the way up, so its actually 2, 3

                        for (int d = 0; d < ashDepth; d++)
                        {
                            int targetY = y + d;

                            if (targetY < topY + boxHeight)
                            {
                                if (Main.tile[x, targetY].HasTile && Main.tile[x, targetY].TileType == ModContent.TileType<BasaltBlockTile>()) // dont repalce with ash unless target is above the botom. of world
                                {
                                    Main.tile[x, targetY].ResetToType(TileID.Ash); 
                                    WorldGen.SquareTileFrame(x, targetY);
                                }
                            }
                        }

                        // make lava cores

                        int underAshY = y + ashDepth;

                        if (underAshY < topY + boxHeight) // make sure target is in bounding box
                        {
                            if (Main.tile[x, underAshY].HasTile && Main.tile[x, underAshY].TileType == ModContent.TileType<BasaltBlockTile>()) 
                            {
                                bool BasaltToLavaChance = WorldGen.genRand.NextBool(4); 

                                if (BasaltToLavaChance == true)
                                {
                                    Main.tile[x, underAshY].ClearTile();
                                    WorldGen.PlaceLiquid(x, underAshY, (byte)LiquidID.Lava, (byte)255);
                                }
                            }
                        }
                    }
                }
            }

            // ash pillars
            for (int p = 0; p < pillarQuota + 3; p++) 
            {
                int pillarCenterX = WorldGen.genRand.Next(randomX + 8, randomX + boxWidth - 8); 
                int randomPillarHeight = WorldGen.genRand.Next(87, 115); 
                int pillarTopY = (topY + boxHeight) - randomPillarHeight;

                for (int pillarY = pillarTopY; pillarY < topY + boxHeight; pillarY++) 
                {
                    int leftEdge = -5 - WorldGen.genRand.Next(0, 3);
                    int rightEdge = 5 + WorldGen.genRand.Next(0, 3);

                    for (int w = leftEdge; w <= rightEdge; w++)
                    {
                        int targetX = pillarCenterX + w;

                        if (w == 0)
                        {
                            Main.tile[targetX, pillarY].ClearTile(); // clear tile to make room for lava
                            WorldGen.PlaceLiquid(targetX, pillarY, (byte)LiquidID.Lava, (byte)255);
                        }
                        else
                        {
                            Main.tile[targetX, pillarY].ResetToType(TileID.Ash);
                            WorldGen.SquareTileFrame(targetX, pillarY);
                        }
                    }
                }
            }

            // fill lava between pillars up to 30 blocks from bottom
            int lavaCeilingY = (topY + boxHeight) - 30;
            for (int x = randomX; x < randomX + boxWidth; x++)
            {
                for (int y = lavaCeilingY; y < topY + boxHeight; y++)
                {
                    if (!Main.tile[x, y].HasTile)
                    {
                        WorldGen.PlaceLiquid(x, y, (byte)LiquidID.Lava, (byte)255);
                    }
                }
            }

            // record biome pos
            BasaltAreaData.SetBounds(randomX, randomX + boxWidth, topY, topY + boxHeight);
        }
    }
}