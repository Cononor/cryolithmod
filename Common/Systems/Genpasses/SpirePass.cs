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
    public class SpireSystem : ModSystem
    {
        public static LocalizedText BuildingSpire { get; private set; }

        public override void SetStaticDefaults()
        {
            BuildingSpire = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(BuildingSpire)}"));
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            string insertAfterPassName = "Floating Islands";
            int insertIndex = tasks.FindIndex(genpass => genpass.Name.Equals(insertAfterPassName));

            if (insertIndex != -1)
            {
                tasks.Insert(insertIndex + 1, new SpirePass("Spire", 200f));
            }
        }
    }

    public class SpirePass : GenPass
    {
        private const int MinStructuresToPlace = 2;
        private const int MaxStructuresToPlace = 5;
        private const int MaxAttempts = 100000;
        private const int MinDistanceFromSpawn = 150;

        public SpirePass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = SpireSystem.BuildingSpire.Value;

            var mod = ModLoader.GetMod("Cryolith");

            int structuresToPlace = WorldGen.genRand.Next(MinStructuresToPlace, MaxStructuresToPlace + 1);
            int placed = 0;
            int attempts = 0;

            // GenVars.worldSurfaceLow marks the true boundary of "space",
            // not Main.worldSurface (which is actually the underground dirt
            // transition, much further down). This is the same field the
            // AeroOre pass already uses for the same reason.
            int spaceBottom = (int)GenVars.worldSurfaceLow;
            int topHalfBottom = spaceBottom / 2;

            // Safety: if a world's space band ever ends up unusually small,
            // guarantee min < max so WorldGen.genRand.Next doesn't throw.
            int minY = 30;
            if (topHalfBottom <= minY)
                topHalfBottom = minY + 1;

            string[] spireStructures =
            {
                "Structures/Spire",
                "Structures/SpireL",
                "Structures/Spire2L", 
                "Structures/Spire2"  
            };


            while (placed < structuresToPlace && attempts < MaxAttempts)
            {
                attempts++;

                int x = WorldGen.genRand.Next(100, Main.maxTilesX - 70);

                if (System.Math.Abs(x - Main.spawnTileX) < MinDistanceFromSpawn)
                    continue;

                int y = WorldGen.genRand.Next(minY, topHalfBottom);

                if (Main.tile[x, y] != null && Main.tile[x, y].LiquidAmount > 0)
                    continue;

                if (Main.tile[x, y] != null && Main.tile[x, y].HasTile)
                    continue; // don't overwrite an existing floating island or terrain

                Point16 origin = new Point16(x, y);
                string structurePath = spireStructures[WorldGen.genRand.Next(spireStructures.Length)];

                Generator.GenerateStructure(
                    structurePath,
                    origin,
                    mod
                );

                placed++;
            }
        }
    }
}