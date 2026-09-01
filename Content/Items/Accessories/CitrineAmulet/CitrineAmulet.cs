using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.GameContent.Creative;
using Cryolith.Content.Items.Materials.Oceani;

namespace Cryolith.Content.Items.Accessories.CitrineAmulet
{
    internal class CitrineAmulet : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            // Reduces mana cost by 9%
            player.manaCost -= 0.09f; 
            
            // Adds 30 max mana
            player.statManaMax2 += 35;

            // Under 20% health condition
            if (player.statLife < player.statLifeMax2 * 0.2f) 
            {
                // Correct way to increase speed by 20% additively
                player.moveSpeed += 0.20f; 
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Coral, 3);
            recipe.AddIngredient(ItemID.Seashell, 5);
            recipe.AddIngredient(ItemID.SharkFin, 1);
            recipe.AddIngredient(ModContent.ItemType<Oceani>(), 1);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}
