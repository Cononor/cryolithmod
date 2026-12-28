using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Cryolith.Content.Items.Accessories.AeroNecklace;

namespace Cryolith.Content.Items.Accessories.AeolusCharm
{
    internal class AeolusCharms : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 30;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 4);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.jumpSpeedBoost += 2.0f;      
            player.maxRunSpeed *= 1.12f;           
            player.moveSpeed += 0.08f;              
            player.noFallDmg = true;               
            player.GetJumpState(ExtraJump.BlizzardInABottle).Enable(); 
            player.lifeRegen += 2;                  

            if (player.statLife < player.statLifeMax2 * 0.20f)
            {
                player.lifeRegen += 6;
                player.maxRunSpeed *= 1.15f;        
                player.runAcceleration *= 1.25f;
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofLight, 5);
            recipe.AddIngredient(ItemID.SoulofFlight, 5);
            recipe.AddIngredient(ItemID.SoulofNight, 5);
            recipe.AddIngredient(ItemID.BlizzardinaBottle, 1);
            recipe.AddIngredient(ModContent.ItemType<AeroNecklaces>(), 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
