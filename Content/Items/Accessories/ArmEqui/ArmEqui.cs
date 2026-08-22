using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using Terraria.GameContent.Creative;
using Cryolith.Content.Items.Accessories.FrostFist;

namespace Cryolith.Content.Items.Accessories.ArmEqui
{
    internal class ArmEqui : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
        }

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 56;
            Item.accessory = true;
            Item.value = Item.sellPrice(gold: 5);
            Item.rare = ItemRarityID.Pink;
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.autoReuseGlove = true;
            player.GetModPlayer<ArmEquiPlayer>().ArmEquiEquipped = true;
            player.meleeScaleGlove = true;
            player.kbGlove = true;
            player.GetAttackSpeed(DamageClass.Melee) += 0.15f;
            player.GetDamage(DamageClass.Melee) += 0.15f;

            if (Main.dayTime)
            {
                player.statDefense *= 1.1f;
                player.statLifeMax2 += 40;
                player.moveSpeed *= 1.03f;
            }
            else
            {
                player.moveSpeed *= 1.1f;
                player.statLifeMax2 += 20;
                player.statDefense *= 1.03f;
                int WerewolfBuffId = BuffID.Werewolf;
                int duration = 60 * 5; 

                if (player.FindBuffIndex(WerewolfBuffId) < 1)
                {
                    player.AddBuff(WerewolfBuffId, duration);
                }
            }

        player.GetModPlayer<ArmEquiPlayer>().ArmEquiEquipped = true;
        }

        public override void AddRecipes()
        {
            Recipe recipe = CreateRecipe();
			recipe.AddIngredient(ItemID.CelestialShell, 1);
			recipe.AddIngredient(ModContent.ItemType<FrostFists>(), 1);
            recipe.Register();
        }
    }
}
