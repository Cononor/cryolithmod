using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using Terraria.IO;
using Terraria.GameContent.Generation;
using Cryolith.Content.Tiles.Basalt.BasaltBlock;
using Cryolith.Content.Tiles.Basalt.BasaltWall;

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
        int boxWidth = 400;
        int MinIsle = 25;
        int MaxIsle = 35;
        int pillarQuota = 25;
        int HellStoneBlob = 9;

        // large worlds 
        if (Main.maxTilesX >= 8400)
        {
            boxWidth = 600;
            MinIsle = 50;
            MaxIsle = 60;
            pillarQuota = 50;
            HellStoneBlob = 12;
        }

        // medium worlds
        else if (Main.maxTilesX >= 6400)
        {
            boxWidth = 500;
            MinIsle = 40;
            MaxIsle = 50;
            pillarQuota = 40;
            HellStoneBlob = 10;
        }

        int minX = 700;  // this and line 43 prevent these biomes from psawing in ash forests
        int maxX = (int)(Main.maxTilesX - 700 - boxWidth);
        
        for (int i = 0; i < boxCount; i++)
        {
            int randomX = WorldGen.genRand.Next(minX, maxX);
            int topY = (int)Main.maxTilesY - 190;
            int boxHeight = 190;
            int clearStartY = topY + 40;  
            int IsleCount = WorldGen.genRand.Next(MinIsle, MaxIsle + 1);
            
            for (int x = randomX; x < randomX + boxWidth; x++) // lines 77 - 81 index all tiels in the thingys, grid by grid, giving you a for loop that has all of 'tile' and their 'Tile' 
            {
                for (int y = topY; y < topY + boxHeight; y++)
                {
                    Tile tile = Main.tile[x, y];

                    if (tile.HasTile && tile.TileType != TileID.Ash)
                    {
                        WorldGen.KillTile(x, y, noItem: true);
                    }
                
                    if (tile.WallType != 0)
                    {
                        tile.WallType = 0;
                    }
                }
            }

            // clearout add lava and smooth
            for (int x = randomX; x < randomX + boxWidth; x++)
            {
                for (int y = clearStartY; y < topY + boxHeight; y++)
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

                    if (y >= topY + 87)  // changed to be bigger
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
                                    WorldGen.PlaceWall(x, targetY, ModContent.WallType<BasaltWallTile>(), mute: true);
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
                                WorldGen.PlaceWall(pillarX, targetY,  ModContent.WallType<BasaltWallTile>(), mute: true);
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
                int randomPillarHeight = WorldGen.genRand.Next(90, 152); 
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

            // hellstone
            for (int b = 0; b < HellStoneBlob; b++)
            {
                int radius = WorldGen.genRand.Next(6, 11);

            int centerX = WorldGen.genRand.Next(randomX + radius, randomX + boxWidth - radius);
            int centerY = WorldGen.genRand.Next(topY + radius, topY + 54);

            int basaltShellThickness = 1;
            int hellstoneRingThickness = 3;

            int hellstoneRadius = radius - basaltShellThickness;
            int lavaRadius = hellstoneRadius - hellstoneRingThickness;

            for (int x = centerX - radius; x <= centerX + radius; x++)
            {
                for (int y = centerY - radius; y <= centerY + radius; y++)
                {
                    if (!WorldGen.InWorld(x, y, 10))
                        continue;

                    int dx = x - centerX;
                    int dy = y - centerY;

                    double dist = System.Math.Sqrt(dx * dx + dy * dy) + WorldGen.genRand.NextFloat(-1.1f, 1.1f);

                    if (dist <= radius)
                    {
                        Main.tile[x, y].WallType = (ushort)ModContent.WallType<BasaltWallTile>();

                        if (dist <= lavaRadius)
                        {
                            Main.tile[x, y].ClearTile();
                            WorldGen.PlaceLiquid(x, y, (byte)LiquidID.Lava, 255);
                        }
                        else if (dist <= hellstoneRadius)
                        {
                            Main.tile[x, y].ResetToType(TileID.Hellstone);
                            WorldGen.SquareTileFrame(x, y);
                        }
                        else
                        {
                            Main.tile[x, y].ResetToType((ushort)ModContent.TileType<BasaltBlockTile>());
                            WorldGen.SquareTileFrame(x, y);
                        }
                    }
                }
            }

            }

            // record biome pos
            BasaltAreaData.SetBounds(randomX, randomX + boxWidth, topY, topY + boxHeight);
        }
    }
}
