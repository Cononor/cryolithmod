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
    public class HellBrdigeSystem : ModSystem
    {
        public static LocalizedText BuildingHellBridgeMessages { get; private set; }

        public override void SetStaticDefaults()
        {
            BuildingHellBridgeMessages = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(BuildingHellBridgeMessages)}"));
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            // run at the very end so BasaltAreaData is already set and liquid settling won't disturb the bridge
            int insertIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Final Cleanup"));
            if (insertIndex != -1)
            {
                tasks.Insert(insertIndex + 1, new BridgePass("Hell Bridges", 200f));
            }
        }
    }

    public class BridgePass : GenPass
    {
        private const int MinStructuresToPlace = 1;
        private const int MaxStructuresToPlace = 3;
        private const int MaxAttempts = 10000;

        public BridgePass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = HellBrdigeSystem.BuildingHellBridgeMessages.Value;

            var mod = ModLoader.GetMod("Cryolith");

            int structuresToPlace = WorldGen.genRand.Next(MinStructuresToPlace, MaxStructuresToPlace + 1);
            int placed = 0;
            int attempts = 0;
            int bridgeWidth = 450;

            List<int> placedBridgeStarts = new List<int>();

            string[] bridgeStructures =
            {
                "Structures/Bridge/bridgemini",
                "Structures/Bridge/bridgelarge"
            };

            while (placed < structuresToPlace && attempts < MaxAttempts)
            {
                attempts++;

                string structurePath = bridgeStructures[WorldGen.genRand.Next(bridgeStructures.Length)];
                Point16 dims = Generator.GetStructureDimensions(structurePath, mod);

                int x = WorldGen.genRand.Next(200, Main.maxTilesX - 200 - dims.X);

                int minSpawnY = Main.maxTilesY - 140;
                int maxSpawnY = Main.maxTilesY - 45 - dims.Y;
                if (maxSpawnY <= minSpawnY)
                    minSpawnY = maxSpawnY - 10;
                
                int y = WorldGen.genRand.Next(minSpawnY, maxSpawnY);

                if (!IsValidUnderworldSpot(x, y))
                    continue;

                int bridgeStart = x;
                int bridgeEnd = x + bridgeWidth;

                // avoid overlapping the Basalt Delta biome
                if (BasaltAreaData.Generated && Overlaps(bridgeStart, bridgeEnd, BasaltAreaData.MinX, BasaltAreaData.MaxX, buffer: 50))
                    continue;

                // avoid overlapping any bridge already placed in this loop
                bool overlapsOtherBridge = false;
                foreach (int existingStart in placedBridgeStarts)
                {
                    if (Overlaps(bridgeStart, bridgeEnd, existingStart, existingStart + bridgeWidth, buffer: 80))
                    {
                        overlapsOtherBridge = true;
                        break;
                    }
                }

                if (overlapsOtherBridge)
                    continue;

                Point16 origin = new Point16(x, y);

                if (!StructureBoundsHelper.IsStructureInBounds(structurePath, origin, mod))
                    continue;

                Generator.GenerateStructure(
                    structurePath,
                    origin,
                    mod
                );


        
                placedBridgeStarts.Add(x);
                placed++;
            }
        }

        private bool IsValidUnderworldSpot(int x, int y)
        {
            if (y < Main.maxTilesY - 200)
                return false;

            Tile tile = Main.tile[x, y];
            if (tile == null)
                return false;

            // Open air (not buried inside solid ash or submerged in lava)
            return !tile.HasTile && tile.LiquidAmount == 0;
        }

        private bool Overlaps(int startA, int endA, int startB, int endB, int buffer = 50)
        {
            return startA <= endB + buffer && endA >= startB - buffer;
        }
    }
}
