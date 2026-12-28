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
    public class IglooSystem : ModSystem
    {
        public static LocalizedText IglooMessage { get; private set; }

        public override void SetStaticDefaults()
        {
            IglooMessage = Language.GetOrRegister(Mod.GetLocalizationKey($"WorldGen.{nameof(IglooMessage)}"));
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int iceIndex = tasks.FindIndex(genpass => genpass.Name.Equals("Ice"));
            if (iceIndex != -1)
            {
                tasks.Insert(iceIndex + 1, new IglooPass("Igloos", 200f));
            }
        }
    }

    public class IglooPass : GenPass
    {
        private const int MinStructuresToPlace = 3;
        private const int MaxStructuresToPlace = 5;
        private const int MaxAttempts = 100000;

        public IglooPass(string name, float loadWeight) : base(name, loadWeight) { }

        protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = IglooSystem.IglooMessage.Value;

            var mod = ModLoader.GetMod("Cryolith");

            int structuresToPlace = WorldGen.genRand.Next(MinStructuresToPlace, MaxStructuresToPlace + 1);
            int placed = 0;
            int attempts = 0;

            string[] spireStructures =
            {
                "Structures/igloo/RuinedIgloo",
                "Structures/igloo/iglooL",
                "Structures/igloo/igloo2L", 
                "Structures/igloo/igloo2"  
            };

            while (placed < structuresToPlace && attempts < MaxAttempts)
            {
                attempts++;

                int x = WorldGen.genRand.Next(0, Main.maxTilesX);
                int y = WorldGen.genRand.Next((int)Main.worldSurface, (int)Main.rockLayer);

                if (!IsUndergroundSnow(x, y))
                    continue;

                Point16 origin = new Point16(x, y);
                string structurePath = spireStructures[WorldGen.genRand.Next(spireStructures.Length)];

                if (!StructureBoundsHelper.IsStructureInBounds(structurePath, origin, mod))
                    continue;

                Generator.GenerateStructure(
                    structurePath,
                    origin,
                    mod
                );

                placed++;
            }
        }

        private bool IsUndergroundSnow(int x, int y)
        {
            if (y < Main.worldSurface || y > Main.rockLayer)
                return false;

            Tile tile = Main.tile[x, y];
            if (tile == null || !tile.HasTile)
                return false;

            return tile.TileType == TileID.SnowBlock
                || tile.TileType == TileID.IceBlock;
        }
    }
}
