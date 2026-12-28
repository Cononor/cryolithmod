using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Cryolith.Content.Items.Accessories.CitrineAmulet;

namespace Cryolith.Content.Items.Accessories.AccInferno
{
    internal class AccInfernos : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            Item.rare = ItemRarityID.LightRed;
            Item.value = Item.sellPrice(gold: 4);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.manaCost -= 0.09f; 
            player.statManaMax2 += 60;
            player.GetDamage(DamageClass.Magic) += 0.05f;
            player.AddBuff(BuffID.Thorns, 3);

            if (player.statLife < player.statLifeMax2 * 0.20f) 
            {
                player.maxRunSpeed += 0.07f; 
                player.AddBuff(BuffID.Inferno, 3);
                player.GetDamage(DamageClass.Magic) += 0.09f;
            }
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.SoulofLight, 5);
            recipe.AddIngredient(ItemID.HellstoneBar, 14);
            recipe.AddIngredient(ItemID.SoulofNight, 5);
            recipe.AddIngredient(ItemID.ObsidianRose, 1);
            recipe.AddIngredient(ModContent.ItemType<CitrineAmulets>(), 1);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
    }
}
