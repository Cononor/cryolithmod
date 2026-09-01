using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Cryolith.Common.Systems.Genpasses.Biomes
{
    // Stores where the (single, randomly-placed) Basalt area actually ended
    // up in this world, so other code - like the biome's IsBiomeActive check -
    // can know its bounds without re-deriving them. Persists across save/load.
    public class BasaltAreaData : ModSystem
    {
        public static bool Generated { get; private set; } = false;

        public static int MinX { get; private set; }
        public static int MaxX { get; private set; }
        public static int MinY { get; private set; }
        public static int MaxY { get; private set; }

        // Called once by BasaltAreaPass right after it finishes generating.
        public static void SetBounds(int minX, int maxX, int minY, int maxY)
        {
            MinX = minX;
            MaxX = maxX;
            MinY = minY;
            MaxY = maxY;
            Generated = true;
        }

        // Small padding (in tiles) so the biome effect doesn't cut off
        // exactly at the structure's literal edge - feels more natural.
        private const int Padding = 20;

        public static bool IsPlayerInside(Player player)
        {
            if (!Generated)
                return false;

            int tileX = (int)(player.position.X / 16f);
            int tileY = (int)(player.position.Y / 16f);

            return tileX >= MinX - Padding
                && tileX <= MaxX + Padding
                && tileY >= MinY - Padding
                && tileY <= MaxY + Padding;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (!Generated)
                return;

            tag["basaltMinX"] = MinX;
            tag["basaltMaxX"] = MaxX;
            tag["basaltMinY"] = MinY;
            tag["basaltMaxY"] = MaxY;
        }

        public override void LoadWorldData(TagCompound tag)
        {
            if (!tag.ContainsKey("basaltMinX"))
            {
                Generated = false;
                return;
            }

            MinX = tag.GetInt("basaltMinX");
            MaxX = tag.GetInt("basaltMaxX");
            MinY = tag.GetInt("basaltMinY");
            MaxY = tag.GetInt("basaltMaxY");
            Generated = true;
        }

        public override void ClearWorld()
        {
            Generated = false;
        }
    }
}
