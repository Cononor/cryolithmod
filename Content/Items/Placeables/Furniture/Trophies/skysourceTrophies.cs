using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Cryolith.Content.Items.Placeables.Furniture.Trophies
{
	public class skysourceTrophies : ModItem
	{
		public override void SetDefaults() {
			Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Furniture.Trophies.skysourceTrophy>());

			Item.width = 32;
			Item.height = 32;
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.buyPrice(0, 1);
		}
	}
}