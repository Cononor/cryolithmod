using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Cryolith.Content.Items.Weapons.Melee.Skyborne
{

	//skysource drop

	public class Skyborne : ModItem
	{
		public override void SetDefaults()
		{
			Item.damage = 61;
			Item.DamageType = DamageClass.Melee;
			Item.width = 64;
			Item.height = 64;
			Item.useTime = 11;
			Item.useAnimation = 11;
			Item.useStyle = ItemUseStyleID.Swing;
			Item.knockBack = 14;
			Item.value = Item.buyPrice(silver: 50);
			Item.rare = ItemRarityID.Orange;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
		}
	}
}
