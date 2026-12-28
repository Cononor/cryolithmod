using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using System.Collections.Generic;
using Terraria.WorldBuilding;
using Terraria.IO;
using Terraria.Localization;
using StructureHelper.API;
using Terraria.DataStructures;
using Cryolith.Common.Systems.Genpasses.Biomes;

namespace Cryolith.Systems.Genpasses
{
    public class BasaltLabSystem : ModSystem
    {
        public static LocalizedText MakingRipoffDreadonLabs { get; private set; }

        public override void SetStaticDefaults()
        {
            MakingRipoffDreadonLabs = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(MakingRipoffDreadonLabs)}"));
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int insertIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Final Cleanup"));
            if (insertIndex != -1)
            {
                tasks.Insert(insertIndex + 1, new LabPass("Creating Ripoff Dreadon Labs", 200f));
            }
        }
    }

    public class LabPass : GenPass
    {
        private const int MinStructuresToPlace = 1;
        private const int MaxStructuresToPlace = 2;
        private const int MaxAttempts = 10000;

        public LabPass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = BasaltLabSystem.MakingRipoffDreadonLabs.Value;

            var mod = ModLoader.GetMod("Cryolith");

            int structuresToPlace = WorldGen.genRand.Next(MinStructuresToPlace, MaxStructuresToPlace + 1);
            int placed = 0;
            int attempts = 0;

            List<int> placedLabStarts = new List<int>();

            string[] LabStructs =
            {
                "Structures/labs/lab1",
                "Structures/labs/lab2",
                "Structures/labs/lab3"
            };

            while (placed < structuresToPlace && attempts < MaxAttempts)
            {
                attempts++;

                string structurePath = LabStructs[WorldGen.genRand.Next(LabStructs.Length)];
                Point16 dims = Generator.GetStructureDimensions(structurePath, mod);

                int minSpawnX = BasaltAreaData.MinX + 10;
                int maxSpawnX = BasaltAreaData.MaxX - dims.X - 10;
                if (maxSpawnX <= minSpawnX)
                break;

                int x = WorldGen.genRand.Next(minSpawnX, maxSpawnX);
                int y = WorldGen.genRand.Next(Main.maxTilesY - 180, Main.maxTilesY - 50); //lowered 


                if (!IsValidUnderworldSpot(x, y))
                    continue;

                if (!BasaltAreaData.Generated)
                    return;

                Point16 origin = new Point16(x, y);
        
                if (!StructureBoundsHelper.IsStructureInBounds(structurePath, origin, mod))
                    continue;


                Generator.GenerateStructure(
                    structurePath,
                    origin,
                    mod
                );


                placedLabStarts.Add(x);
                placed++;
            }
        }

        private bool IsValidUnderworldSpot(int x, int y)
        {
            if (y < Main.maxTilesY - 170)
                return false;

            Tile tile = Main.tile[x, y];
            if (tile == null)
                return false;

            return tile.HasTile && tile.LiquidAmount == 0;
        }

        private bool Overlaps(int startA, int endA, int startB, int endB, int buffer = 50)
        {
            return startA <= endB + buffer && endA >= startB - buffer;
        }
    }
}

