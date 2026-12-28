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
    public class SlimeCoveSystem : ModSystem
    {
        public static LocalizedText CarvingSlimyCovesMessages { get; private set; }

        public override void SetStaticDefaults()
        {
            CarvingSlimyCovesMessages = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(CarvingSlimyCovesMessages)}"));
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int fullCavernIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Rock Layer Caves"));
            if (fullCavernIndex != -1)
            {
                tasks.Insert(fullCavernIndex + 1, new SlimeCovePass("Rock Layer Caves", 200f));
            }
        }
    }

    public class SlimeCovePass : GenPass
    {
        private const int MinStructuresToPlace = 6;
        private const int MaxStructuresToPlace = 9;
        private const int MaxAttempts = 10000;

        public SlimeCovePass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = SlimeCoveSystem.CarvingSlimyCovesMessages.Value;

            var mod = ModLoader.GetMod("Cryolith");

            int structuresToPlace = WorldGen.genRand.Next(MinStructuresToPlace, MaxStructuresToPlace + 1);
            int placed = 0;
            int attempts = 0;

            while (placed < structuresToPlace && attempts < MaxAttempts)
            {
                attempts++;

                int x = WorldGen.genRand.Next(0, Main.maxTilesX);
                int y = WorldGen.genRand.Next((int)Main.rockLayer, Main.maxTilesY - 200);

                if (!IsCavern(x, y))
                    continue;

                Point16 origin = new Point16(x, y);

                var structurePath =  "Structures/slimecove";

                if (!StructureBoundsHelper.IsStructureInBounds(structurePath, origin, mod))
                    continue;

                Generator.GenerateStructure(
                    "Structures/slimecove",
                    origin,
                    mod
                );

                placed++;
            }
        }

        private bool IsCavern(int x, int y)
        {
            if (y < Main.rockLayer)
                return false;

            Tile tile = Main.tile[x, y];
            if (tile == null || !tile.HasTile)
                return false;

            return tile.TileType == TileID.Stone;
        }
    }
}