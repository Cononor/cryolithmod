using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Cryolith.Content.Tiles.Basalt.BasaltWall
{
	public class BasaltWallTile : ModWall
	{
		public override void SetStaticDefaults()
		{
			Main.wallHouse[Type] = true;

            //DustType = DustID.LavaCloud;
			VanillaFallbackOnModDeletion = WallID.DiamondGemspark;

			AddMapEntry(new Color(31, 4, 2));
		}

		public override void NumDust(int i, int j, bool fail, ref int num) {
			num = fail ? 1 : 3;
		}
	}
}