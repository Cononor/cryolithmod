using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Cryolith.Content.Projectiles.BrightBolt;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;

namespace Cryolith.Content.Items.Weapons.Magic.GlacialStorm
{
    public class GlacialStorms : ModItem
    {
        private const float AngularVarianceDegrees = 2f;
        private const float AngularJitterDegrees = 0.7f;

        public override void SetDefaults()
        {
            Item.damage = 50;
            Item.mana = 12;
            Item.DamageType = DamageClass.Magic;
            Item.width = 28;
            Item.height = 30;
            Item.useTime = 4;
            Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.knockBack = 5f;
            Item.value = Item.sellPrice(0, 5, 0, 0);
            Item.rare = ItemRarityID.Yellow;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<BrightBolt>();
            Item.shootSpeed = 12f;
            Item.noMelee = true;
            Item.channel = true;
        }

        public override void ModifyManaCost(Player player, ref float reduce, ref float mult)
        {
            if (player.statLife < player.statLifeMax2 / 4.5f)
            {
                mult *= 0.6f;
            }
        }

        public override void HoldItem(Player player)
        {
            Item.damage = 51;
            Item.shoot = ModContent.ProjectileType<BrightBolt>();
            Item.mana = 7;
            Item.useTime = 4;
            Item.useAnimation = 12;
            Item.knockBack = 5;
            Item.width = 28;
            Item.height = 30;
            Item.autoReuse = true;
            Item.UseSound = SoundID.Item71;
            Item.SetWeaponValues(51, 5, 9);
            Item.reuseDelay = 14;
        }

        public override void UpdateInventory(Player player)
        {
        }
    }
}
