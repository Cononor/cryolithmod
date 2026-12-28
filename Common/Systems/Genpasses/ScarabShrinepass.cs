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
    public class ScarabShrineSystem : ModSystem
    {
        public static LocalizedText ScarabShrineMessage { get; private set; }

        public override void SetStaticDefaults()
        {
            ScarabShrineMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(ScarabShrineMessage)}"));
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int fullDesertIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Full Desert"));
            if (fullDesertIndex != -1)
            {
                tasks.Insert(fullDesertIndex + 1, new ScarabShrinePass("Scarab Shrine", 200f));
            }
        }
    }

    public class ScarabShrinePass : GenPass
    {
        private const int MinStructuresToPlace = 2;
        private const int MaxStructuresToPlace = 4;
        private const int MaxAttempts = 10000;

        public ScarabShrinePass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = ScarabShrineSystem.ScarabShrineMessage.Value;

            var mod = ModLoader.GetMod("Cryolith");

            int structuresToPlace = WorldGen.genRand.Next(MinStructuresToPlace, MaxStructuresToPlace + 1);
            int placed = 0;
            int attempts = 0;

            while (placed < structuresToPlace && attempts < MaxAttempts)
            {
                attempts++;

                int x = WorldGen.genRand.Next(0, Main.maxTilesX);
                int y = WorldGen.genRand.Next((int)Main.rockLayer, Main.maxTilesY - 200);

                if (!IsSandstoneCavern(x, y))
                    continue;

                Point16 origin = new Point16(x, y);

                var structurePath =  "Structures/ScarabShrine";

                if (!StructureBoundsHelper.IsStructureInBounds(structurePath, origin, mod))
                    continue;

                Generator.GenerateStructure(
                    "Structures/ScarabShrine",
                    origin,
                    mod
                );

                placed++;
            }
        }

        private bool IsSandstoneCavern(int x, int y)
        {
            if (y < Main.rockLayer)
                return false;

            Tile tile = Main.tile[x, y];
            if (tile == null || !tile.HasTile)
                return false;

            return tile.TileType == TileID.Sandstone
                || tile.TileType == TileID.HardenedSand;
        }
    }
}