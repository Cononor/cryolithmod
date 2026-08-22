using Cryolith.Content.Items.Accessories.CharmCryoBliz;
using Cryolith.Content.Items.Weapons.Magic.GlacialStorm;
using Cryolith.Content.Items.Weapons.Melee.Skyborne;
using Cryolith.Content.Items.Weapons.Ranged.Iceshot;
using Cryolith.Content.Items.Weapons.Ranged.Soarling;
using Cryolith.Content.NPCs.Bosses;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Cryolith.Content.Items.Consumables
{
    public class SkySourceBossBag : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.BossBag[Type] = true;
            ItemID.Sets.PreHardmodeLikeBossBag[Type] = true;
            Item.ResearchUnlockCount = 5;
        }

        public override void SetDefaults()
        {
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.width = 24;
            Item.height = 24;
            Item.rare = ItemRarityID.Purple;
            Item.expert = true;
        }

        public override bool CanRightClick()
        {
            return true;
        }

        public override void ModifyItemLoot(ItemLoot itemLoot)
        {
            itemLoot.Add(ItemDropRule.Common(ModContent.ItemType<CharmCryoBlizs>()));
            ItemDropRule.OneFromOptions(1, ModContent.ItemType<Skyborne>(),ModContent.ItemType<GlacialStorms>(), ModContent.ItemType<Iceshot>(), ModContent.ItemType<Soarling>());
            ItemDropRule.MasterModeCommonDrop(ModContent.ItemType<Items.Placeables.Relics.skysourceRelic>());
        }
    }
}