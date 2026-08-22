using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Cryolith.Content.Items.Weapons.Melee.Elim
{
	//insta kill lol

	public class Elim : ModItem
	{
		public override void SetDefaults()
		{
			Item.damage = 9999999;
			Item.DamageType = DamageClass.Melee;
			Item.width = 16;
			Item.height = 16;
			Item.useTime = 1;
			Item.useAnimation = 1;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 30;
			Item.value = Item.buyPrice(platinum: 999);
			Item.rare = ItemRarityID.White;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
		}
	}
}