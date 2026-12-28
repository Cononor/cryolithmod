using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.GameContent.Creative;
using Cryolith.Content.Items.Placeables.Ore.Aero;

namespace Cryolith.Content.Items.Accessories.AeroNecklace
{
    internal class AeroNecklaces : ModItem
    {

        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {           
            player.jumpSpeedBoost += 2.3f;
            player.MaxRunSpeed += 0.14f; 

            if (player.statLife < player.statLifeMax2 * 0.2f) 
            {
                player.lifeRegen += 9; 
                player.moveSpeed += 0.03f; 
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.Feather, 3);
            recipe.AddIngredient(ItemID.Cloud, 20);
            recipe.AddIngredient(ModContent.ItemType<Aerobar>(), 7);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }
    }
}
