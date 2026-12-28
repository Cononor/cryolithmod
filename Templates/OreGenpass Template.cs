/*

// ============================================================================
// ORE / VEIN GENPASS TEMPLATE
// ============================================================================
// Use this as a starting point for scattering many small tile "blobs" around
// the world - ore veins, gem clusters, crystal patches, or anything that
// should appear as lots of small deposits rather than a handful of large
// hand-placed structures (that's what StructureGenpassTemplate.cs is for).
//
// HOW TO USE THIS FILE:
//   1. Copy this file into Common/Systems/Genpasses/ and rename it
//      (e.g. "CopperVeinPass.cs").
//   2. Find-and-replace "TEMPLATE" -> your ore's name (e.g. "CopperVein").
//   3. Fill in the sections marked ">>> SET THIS <<<" below.
//   4. Replace TEMPLATEOre with your actual ModTile class.
// ============================================================================

using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.GameContent.Generation;
using System.Collections.Generic;
using Terraria.WorldBuilding;
using Terraria.IO;
using Terraria.Localization;
using System;
// >>> SET THIS <<< import your ore tile's namespace
// using Cryolith.Content.Tiles.TEMPLATE;

namespace Cryolith.Systems.Genpasses
{
    public class TEMPLATEOrePassSystem : ModSystem
    {
        public static LocalizedText TEMPLATEOreMessage { get; private set; }

        public override void SetStaticDefaults()
        {
            TEMPLATEOreMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(TEMPLATEOreMessage)}"));
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            // >>> SET THIS <<<
            // "Shinies" is vanilla's own ore-placement pass, so inserting
            // right after it is a good default for most ores. Change this
            // if you specifically need your ore to generate before/after
            // some other terrain feature (e.g. after "Full Desert" if your
            // ore should only ever end up inside sandstone).
            string insertAfterPassName = "Shinies";

            int insertIndex = tasks.FindIndex(genpass => genpass.Name.Equals(insertAfterPassName));
            if (insertIndex != -1)
            {
                tasks.Insert(insertIndex + 1, new TEMPLATEOreGenPass("TEMPLATE Ore", 100f));
            }
        }
    }
m
    public class TEMPLATEOreGenPass : GenPass
    {
        public TEMPLATEOreGenPass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = TEMPLATEOrePassSystem.TEMPLATEOreMessage.Value;

            // ----------------------------------------------------------------
            // DENSITY / SPAWN RATE
            // ----------------------------------------------------------------
            // >>> SET THIS <<<
            // Unlike the structure template's fixed Min/Max count, ore veins
            // scale with map size using a multiplier against total tile area.
            // This keeps density consistent whether the world is small,
            // medium, or large.
            //
            //   5E-06  (0.000005) -> sparse, roughly matches vanilla ore rarity
            //   1E-05  (0.00001)  -> moderately common
            //   3E-05+ (0.00003+) -> very common / everywhere
            //
            // To reduce spawn rate by X%, multiply this number by (1 - X/100).
            // Example: cutting the rate by 60% -> multiply by 0.4.
            const double densityMultiplier = 5E-06;
            int attempts = (int)((Main.maxTilesX * Main.maxTilesY) * densityMultiplier);

            // ----------------------------------------------------------------
            // X BOUNDARY
            // ----------------------------------------------------------------
            // >>> SET THIS <<<
            // Full width (default), staying a little clear of the map edges:
            int minX = 50;
            int maxX = Main.maxTilesX - 50;

            // Middle two quadrants only (25%-75% of map width):
            // int quarterX = Main.maxTilesX / 4;
            // int minX = quarterX;
            // int maxX = Main.maxTilesX - quarterX;

            // ----------------------------------------------------------------
            // Y BOUNDARY ("depth")
            // ----------------------------------------------------------------
            // >>> SET THIS <<<
            // minDepth/maxDepth define the full vertical band this ore can
            // spawn in. Key reference points:
            //   0                    -> top of the world (space)
            //   Main.worldSurface    -> surface/underground boundary
            //   Main.rockLayer       -> underground/cavern boundary
            //   Main.maxTilesY - 200 -> just above the underworld/lava
            int minDepth = 10;
            int maxDepth = (int)GenVars.worldSurfaceLow + 20;

            // OPTIONAL: restrict to only the top half (or any fraction) of
            // that band instead of the full range. Useful for "near-surface
            // only" ores. Delete this block if you want the full band.
            int topHalfMaxDepth = minDepth + (maxDepth - minDepth) / 2;
            maxDepth = topHalfMaxDepth;

            // ----------------------------------------------------------------
            // BLOB SIZE
            // ----------------------------------------------------------------
            // >>> SET THIS <<<
            // Radius (in tiles) of each individual ore deposit. Small values
            // = tiny scattered nuggets, large values = big chunky veins.
            int minRadius = 3;
            int maxRadius = 8;

            // >>> SET THIS <<< match your actual ModTile class
            // int oreTileType = ModContent.TileType<TEMPLATEOre>();
            int oreTileType = 0; // placeholder - replace with the line above

            for (int k = 0; k < attempts; k++)
            {
                int centerX = WorldGen.genRand.Next(minX, maxX);
                int centerY = WorldGen.genRand.Next(minDepth, maxDepth);

                // OPTIONAL: biome/tile constraint before placing this blob.
                // Uncomment and adjust if this ore should only spawn inside
                // a specific terrain type (e.g. only inside existing stone,
                // or only inside sandstone for a desert-exclusive ore):
                //
                // Tile centerTile = Main.tile[centerX, centerY];
                // if (centerTile == null || !centerTile.HasTile) continue;
                // if (centerTile.TileType != TileID.Stone) continue;

                int radius = WorldGen.genRand.Next(minRadius, maxRadius + 1);

                for (int x = centerX - radius; x <= centerX + radius; x++)
                {
                    for (int y = centerY - radius; y <= centerY + radius; y++)
                    {
                        if (!WorldGen.InWorld(x, y))
                            continue;

                        // Circular blob shape check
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

*/