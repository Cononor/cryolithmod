using System.Reflection;
using StructureHelper.API;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;

namespace Cryolith.Systems.Genpasses
{
    public static class StructureBoundsHelper
    {
        public static bool IsStructureInBounds(
            string structurePath,
            Point16 origin,
            Mod mod,
            int horizontalFluff = 350,
            int verticalFluff = 42)
        {
            Point16 dims = Generator.GetStructureDimensions(structurePath, mod);

            int rightX = origin.X + dims.X;
            int bottomY = origin.Y + dims.Y;

            bool withinHorizontal = origin.X >= horizontalFluff && rightX <= Main.maxTilesX - horizontalFluff;
            bool withinVertical = origin.Y >= verticalFluff && bottomY <= Main.maxTilesY - verticalFluff;

            return withinHorizontal && withinVertical;
        }
    }
}

