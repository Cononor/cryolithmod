using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.GameContent.Creative;
using Cryolith.Content.Items.Placeables.Ore.Citrine;

namespace Cryolith.Content.Items.Armour.CitrineArmour
{
    [AutoloadEquip(EquipType.Head)]
    internal class CitrineHelmet : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
            ArmorIDs.Head.Sets.DrawsBackHairWithoutHeadgear[Item.headSlot] = true;
        }

        public override void SetDefaults()
        {
            Item.width = 18;
            Item.height = 18;
            Item.value = Item.buyPrice(gold: 2);
            Item.rare = ItemRarityID.Blue;
            Item.defense = 6;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<CitrineBreastPlate>() && legs.type == ModContent.ItemType<CitrineGreaves>();
        }

        public override void UpdateEquip(Player player)
        {
            player.statManaMax2 += 25; // increase max mana by 5 
        }

        public override void UpdateArmorSet(Player player)
        {
            if (player.statLife > player.statLifeMax2 * 0.8f) // over 80% health
            {
                player.GetDamage(DamageClass.Magic) += 0.15f;
            }

            player.GetDamage(DamageClass.Magic) += 0.10f;
        }


        public override void AddRecipes()
		{
			Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ModContent.ItemType<Citrinebar>(), 15);
			recipe.AddTile(TileID.Anvils);
			recipe.Register();
		}
    }
}


/*

70 max mana
21 def
15 percent magic damage over 80 percent hp set
10 percent amgic damage set

*/