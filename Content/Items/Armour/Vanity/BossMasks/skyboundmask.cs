using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Cryolith.Content.Items.Armour.Vanity.BossMasks
{
	[AutoloadEquip(EquipType.Head)]
	public class skyboundMask : ModItem
	{
		public override void SetDefaults() {
			Item.width = 22;
			Item.height = 28;

			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 75);
			Item.vanity = true;
			Item.maxStack = 1;
		}
	}
}