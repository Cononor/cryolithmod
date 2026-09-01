/*

// ============================================================================
// STRUCTURE GENPASS TEMPLATE
// ============================================================================
// Use this as a starting point for any new StructureHelper structure that
// needs to spawn somewhere during world generation (a shrine, ruin, igloo,
// dungeon room, etc).
//
// HOW TO USE THIS FILE:
//   1. Copy this file into Common/Systems/Genpasses/ and rename it
//      (e.g. "TreehousePass.cs").
//   2. Do a find-and-replace of "TEMPLATE" -> your structure's name
//      (e.g. "Treehouse"). This renames both classes and the message key.
//   3. Fill in the sections marked with ">>> SET THIS <<<" below.
//   4. Update the .shstruct path to match your actual structure file.
// ============================================================================

using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using System.Collections.Generic;
using Terraria.WorldBuilding;
using Terraria.IO;
using Terraria.Localization;
using Microsoft.Xna.Framework;
using StructureHelper.API;
using Terraria.DataStructures;

namespace Cryolith.Systems.Genpasses
{
    public class TEMPLATESystem : ModSystem
    {
        public static LocalizedText TEMPLATEMessage { get; private set; }

        public override void SetStaticDefaults()
        {
            TEMPLATEMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(TEMPLATEMessage)}"));
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            // >>> SET THIS <<<
            // The genpass to insert AFTER. This must match the pass's internal
            // Name property, which is NOT always the same as the loading-screen
            // text you see in-game (e.g. the screen says "Desertification" but
            // the internal name is "Full Desert"; the screen says "Adding snow"
            // but the internal name is "Ice"; etc).
            //
            // If you're not sure of the exact internal name, temporarily add:
            //     foreach (var t in tasks) Mod.Logger.Info($"GenPass: {t.Name}");
            // at the top of this method, generate a world, and check client.log
            // for the full list. Remove the logging once you've confirmed the name.
            string insertAfterPassName = "Full Desert";

            int insertIndex = tasks.FindIndex(genpass => genpass.Name.Equals(insertAfterPassName));
            if (insertIndex != -1)
            {
                // The 200f here is the pass's "load weight" - it only affects
                // how much of the loading bar this step visually takes up.
                // It does not affect placement logic. Safe to leave as-is.
                tasks.Insert(insertIndex + 1, new TEMPLATEPass("TEMPLATE Structure", 200f));
            }
        }
    }

    public class TEMPLATEPass : GenPass
    {
        // ------------------------------------------------------------------
        // STRUCTURE COUNT
        // ------------------------------------------------------------------
        // How many copies of this structure spawn per world. A random value
        // is rolled between Min and Max (inclusive) every time a new world
        // is generated, so no two worlds have exactly the same count.
        //
        //   - For a rare, unique landmark: Min = 1, Max = 1 or 2
        //   - For a semi-common structure: Min = 3, Max = 6
        //   - For something meant to be everywhere (ore-vein-like density):
        //     Min = 20+, Max = 40+
        //
        // If nothing is spawning at all, the FIRST thing to check is whether
        // MaxAttempts (below) is large enough for your target tile type to
        // reasonably be found that many times by random chance. A narrow biome
        // needs a much higher MaxAttempts than a common one.
        private const int MinStructuresToPlace = 4;
        private const int MaxStructuresToPlace = 7;

        // How many random (x, y) points to test before giving up. If your
        // target tile type is rare (e.g. a narrow biome band), raise this.
        // 100,000 is a safe, generous default that works even for fairly
        // rare placement conditions without noticeably slowing world gen.
        private const int MaxAttempts = 100000;

        public TEMPLATEPass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = TEMPLATESystem.TEMPLATEMessage.Value;

            var mod = ModLoader.GetMod("Cryolith");

            int structuresToPlace = WorldGen.genRand.Next(MinStructuresToPlace, MaxStructuresToPlace + 1);
            int placed = 0;
            int attempts = 0;

            while (placed < structuresToPlace && attempts < MaxAttempts)
            {
                attempts++;

                // ------------------------------------------------------------
                // X BOUNDARY
                // ------------------------------------------------------------
                // >>> SET THIS <<<
                // Full-width search (default):
                int x = WorldGen.genRand.Next(0, Main.maxTilesX);

                // Middle-of-map only (e.g. avoiding ocean edges), uncomment
                // and adjust the fraction as needed:
                // int quarterX = Main.maxTilesX / 4;
                // int x = WorldGen.genRand.Next(quarterX, Main.maxTilesX - quarterX);

                // One specific side of the map only (e.g. "only in the left
                // half", useful for splitting content left/right):
                // int x = WorldGen.genRand.Next(0, Main.maxTilesX / 2);

                // ------------------------------------------------------------
                // Y BOUNDARY
                // ------------------------------------------------------------
                // >>> SET THIS <<<
                // Choose ONE of the patterns below depending on where this
                // structure should live. Terraria's key vertical landmarks:
                //   0                       -> top of the world (space)
                //   Main.worldSurface       -> surface/underground boundary
                //   Main.rockLayer          -> underground/cavern boundary
                //   Main.maxTilesY - 200    -> just above the underworld/lava

                // Underground band (caverns and below):
                int y = WorldGen.genRand.Next((int)Main.rockLayer, Main.maxTilesY - 200);

                // Between surface and cavern layer (dirt/rock layer only):
                // int y = WorldGen.genRand.Next((int)Main.worldSurface, (int)Main.rockLayer);

                // Near the true ground surface - this needs the column-scan
                // approach below instead of a fixed range, since surface
                // height varies by world seed and by hills/valleys. See
                // TryFindColumnSurfaceY() further down for the surface-aware
                // version if your structure needs to sit on top of the ground
                // rather than at a fixed depth band.

                if (!MeetsPlacementConditions(x, y))
                    continue;

                Point16 origin = new Point16(x, y);

                Generator.GenerateStructure(
                    "Structures/TEMPLATE", // >>> SET THIS <<< match your .shstruct path (no extension)
                    origin,
                    mod
                );

                placed++;
            }
        }

        // --------------------------------------------------------------------
        // TILE / BIOME CONSTRAINT
        // --------------------------------------------------------------------
        // >>> SET THIS <<<
        // This is what actually determines "is this a valid spot". Swap the
        // TileID checks below for whatever tile(s) genuinely only appear in
        // your target biome. A few common ones:
        //   TileID.Sand, TileID.HardenedSand, TileID.Sandstone  -> desert
        //   TileID.SnowBlock, TileID.IceBlock                   -> tundra/ice
        //   TileID.Mud, TileID.JungleGrass                      -> jungle
        //   TileID.Ash, TileID.Obsidian                         -> underworld
        //   TileID.Ebonstone, TileID.Crimstone                  -> evil biomes
        private bool MeetsPlacementConditions(int x, int y)
        {
            Tile tile = Main.tile[x, y];
            if (tile == null || !tile.HasTile)
                return false;

            bool correctTileType = tile.TileType == TileID.Sandstone
                || tile.TileType == TileID.HardenedSand;

            if (!correctTileType)
                return false;

            // OPTIONAL: additional biome constraint on top of the tile check.
            // Useful if the tile type alone isn't specific enough (e.g. sand
            // exists both in deserts and on ocean beaches). Uncomment and
            // adjust as needed - these read the world's biome-tracking data
            // at the given tile position via WorldGen's scanning utilities,
            // or you can do a local tile-scan in a radius around (x, y) if
            // no built-in biome flag covers your case.
            //
            // if (!IsNearBiome(x, y, someRadius: 50))
            //     return false;

            return true;
        }

        // --------------------------------------------------------------------
        // OPTIONAL: surface-following placement (use instead of a fixed Y
        // range when your structure needs to sit ON TOP of the ground rather
        // than at a fixed depth). Scans downward from the sky at column x
        // until it hits the first solid tile, which is the true ground
        // height at that column regardless of world seed or terrain shape.
        // --------------------------------------------------------------------
        private bool TryFindColumnSurfaceY(int x, out int surfaceY)
        {
            surfaceY = 0;

            for (int y = 0; y < Main.maxTilesY; y++)
            {
                Tile tile = Main.tile[x, y];
                if (tile == null || !tile.HasTile)
                    continue;

                if (WorldGen.SolidTile(x, y))
                {
                    surfaceY = y;
                    return true;
                }
            }

            return false;
        }
    }
}

*/











/*


// ============================================================================
// STRUCTURE SPACE GENPASS TEMPLATE
// ============================================================================
// Use this as a starting point for any new StructureHelper structure that
// needs to spawn somewhere during world generation (a shrine, ruin, igloo,
// dungeon room, etc).
//
// HOW TO USE THIS FILE:
//   1. Copy this file into Common/Systems/Genpasses/ and rename it
//      (e.g. "TreehousePass.cs").
//   2. Do a find-and-replace of "TEMPLATE" -> your structure's name
//      (e.g. "Treehouse"). This renames both classes and the message key.
//   3. Fill in the sections marked with ">>> SET THIS <<<" below.
//   4. Update the .shstruct path to match your actual structure file.
// ============================================================================

using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using System.Collections.Generic;
using Terraria.WorldBuilding;
using Terraria.IO;
using Terraria.Localization;
using Microsoft.Xna.Framework;
using StructureHelper.API;
using Terraria.DataStructures;

namespace Cryolith.Systems.Genpasses
{
    public class TEMPLATESystem : ModSystem
    {
        public static LocalizedText TEMPLATEMessage { get; private set; }

        public override void SetStaticDefaults()
        {
            TEMPLATEMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(TEMPLATEMessage)}"));
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            // >>> SET THIS <<<
            // The genpass to insert AFTER. This must match the pass's internal
            // Name property, which is NOT always the same as the loading-screen
            // text you see in-game (e.g. the screen says "Desertification" but
            // the internal name is "Full Desert"; the screen says "Adding snow"
            // but the internal name is "Ice"; etc).
            //
            // If you're not sure of the exact internal name, temporarily add:
            //     foreach (var t in tasks) Mod.Logger.Info($"GenPass: {t.Name}");
            // at the top of this method, generate a world, and check client.log
            // for the full list. Remove the logging once you've confirmed the name.
            string insertAfterPassName = "Full Desert";

            int insertIndex = tasks.FindIndex(genpass => genpass.Name.Equals(insertAfterPassName));
            if (insertIndex != -1)
            {
                // The 200f here is the pass's "load weight" - it only affects
                // how much of the loading bar this step visually takes up.
                // It does not affect placement logic. Safe to leave as-is.
                tasks.Insert(insertIndex + 1, new TEMPLATEPass("TEMPLATE Structure", 200f));
            }
        }
    }

    public class TEMPLATEPass : GenPass
    {
        // ------------------------------------------------------------------
        // STRUCTURE COUNT
        // ------------------------------------------------------------------
        // How many copies of this structure spawn per world. A random value
        // is rolled between Min and Max (inclusive) every time a new world
        // is generated, so no two worlds have exactly the same count.
        //
        //   - For a rare, unique landmark: Min = 1, Max = 1 or 2
        //   - For a semi-common structure: Min = 3, Max = 6
        //   - For something meant to be everywhere (ore-vein-like density):
        //     Min = 20+, Max = 40+
        //
        // If nothing is spawning at all, the FIRST thing to check is whether
        // MaxAttempts (below) is large enough for your target tile type to
        // reasonably be found that many times by random chance. A narrow biome
        // needs a much higher MaxAttempts than a common one.
        private const int MinStructuresToPlace = 4;
        private const int MaxStructuresToPlace = 7;

        // How many random (x, y) points to test before giving up. If your
        // target tile type is rare (e.g. a narrow biome band), raise this.
        // 100,000 is a safe, generous default that works even for fairly
        // rare placement conditions without noticeably slowing world gen.
        private const int MaxAttempts = 100000;

        public TEMPLATEPass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = TEMPLATESystem.TEMPLATEMessage.Value;

            var mod = ModLoader.GetMod("Cryolith");

            int structuresToPlace = WorldGen.genRand.Next(MinStructuresToPlace, MaxStructuresToPlace + 1);
            int placed = 0;
            int attempts = 0;

            while (placed < structuresToPlace && attempts < MaxAttempts)
            {
                attempts++;

                // ------------------------------------------------------------
                // X BOUNDARY
                // ------------------------------------------------------------
                // >>> SET THIS <<<
                // Full-width search (default):
                int x = WorldGen.genRand.Next(0, Main.maxTilesX);

                // Middle-of-map only (e.g. avoiding ocean edges), uncomment
                // and adjust the fraction as needed:
                // int quarterX = Main.maxTilesX / 4;
                // int x = WorldGen.genRand.Next(quarterX, Main.maxTilesX - quarterX);

                // One specific side of the map only (e.g. "only in the left
                // half", useful for splitting content left/right):
                // int x = WorldGen.genRand.Next(0, Main.maxTilesX / 2);

                // PRESET: middle fifth of the map width only (40%-60%).
                // Uncomment this block (and comment out whichever X line
                // you're currently using above) to use it:
                // int fifthX = Main.maxTilesX / 5;
                // int x = WorldGen.genRand.Next(fifthX * 2, fifthX * 3);

                // ------------------------------------------------------------
                // Y BOUNDARY
                // ------------------------------------------------------------
                // >>> SET THIS <<<
                // Choose ONE of the patterns below depending on where this
                // structure should live. Terraria's key vertical landmarks:
                //   0                       -> top of the world (space)
                //   Main.worldSurface       -> surface/underground boundary
                //   Main.rockLayer          -> underground/cavern boundary
                //   Main.maxTilesY - 200    -> just above the underworld/lava

                // Underground band (caverns and below):
                int y = WorldGen.genRand.Next((int)Main.rockLayer, Main.maxTilesY - 200);

                // PRESET: space only, roughly the sky band above the surface.
                // GenVars.worldSurfaceLow marks the lower boundary of "space"
                // in vanilla's own ore-placement code (see the AeroOre example),
                // so it's a reliable stand-in for "still counts as space" here:
                // int y = WorldGen.genRand.Next(10, (int)GenVars.worldSurfaceLow);

                // PRESET COMBO: space + middle fifth of the map, together.
                // This is the one that matches "only spawn in space in the
                // middle fifth of the world" - uncomment both lines below
                // and comment out whichever x/y lines you're currently using
                // above, so only this pair is active:
                // int fifthX = Main.maxTilesX / 5;
                // int x = WorldGen.genRand.Next(fifthX * 2, fifthX * 3);
                // int y = WorldGen.genRand.Next(10, (int)GenVars.worldSurfaceLow);

                // Between surface and cavern layer (dirt/rock layer only):
                // int y = WorldGen.genRand.Next((int)Main.worldSurface, (int)Main.rockLayer);

                // Near the true ground surface - this needs the column-scan
                // approach below instead of a fixed range, since surface
                // height varies by world seed and by hills/valleys. See
                // TryFindColumnSurfaceY() further down for the surface-aware
                // version if your structure needs to sit on top of the ground
                // rather than at a fixed depth band.

                if (!MeetsPlacementConditions(x, y))
                    continue;

                Point16 origin = new Point16(x, y);

                Generator.GenerateStructure(
                    "Structures/TEMPLATE", // >>> SET THIS <<< match your .shstruct path (no extension)
                    origin,
                    mod
                );

                placed++;
            }
        }

        // --------------------------------------------------------------------
        // TILE / BIOME CONSTRAINT
        // --------------------------------------------------------------------
        // >>> SET THIS <<<
        // This is what actually determines "is this a valid spot". Swap the
        // TileID checks below for whatever tile(s) genuinely only appear in
        // your target biome. A few common ones:
        //   TileID.Sand, TileID.HardenedSand, TileID.Sandstone  -> desert
        //   TileID.SnowBlock, TileID.IceBlock                   -> tundra/ice
        //   TileID.Mud, TileID.JungleGrass                      -> jungle
        //   TileID.Ash, TileID.Obsidian                         -> underworld
        //   TileID.Ebonstone, TileID.Crimstone                  -> evil biomes
        private bool MeetsPlacementConditions(int x, int y)
        {
            Tile tile = Main.tile[x, y];
            if (tile == null || !tile.HasTile)
                return false;

            bool correctTileType = tile.TileType == TileID.Sandstone
                || tile.TileType == TileID.HardenedSand;

            if (!correctTileType)
                return false;

            // OPTIONAL: additional biome constraint on top of the tile check.
            // Useful if the tile type alone isn't specific enough (e.g. sand
            // exists both in deserts and on ocean beaches). Uncomment and
            // adjust as needed - these read the world's biome-tracking data
            // at the given tile position via WorldGen's scanning utilities,
            // or you can do a local tile-scan in a radius around (x, y) if
            // no built-in biome flag covers your case.
            //
            // if (!IsNearBiome(x, y, someRadius: 50))
            //     return false;

            return true;
        }

        // --------------------------------------------------------------------
        // OPTIONAL: surface-following placement (use instead of a fixed Y
        // range when your structure needs to sit ON TOP of the ground rather
        // than at a fixed depth). Scans downward from the sky at column x
        // until it hits the first solid tile, which is the true ground
        // height at that column regardless of world seed or terrain shape.
        // --------------------------------------------------------------------
        private bool TryFindColumnSurfaceY(int x, out int surfaceY)
        {
            surfaceY = 0;

            for (int y = 0; y < Main.maxTilesY; y++)
            {
                Tile tile = Main.tile[x, y];
                if (tile == null || !tile.HasTile)
                    continue;

                if (WorldGen.SolidTile(x, y))
                {
                    surfaceY = y;
                    return true;
                }
            }

            return false;
        }
    }
}

*/