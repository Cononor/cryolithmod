using Cryolith.Content.Items.Placeables.Ore.Citrine;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;

namespace Cryolith.GlobalNPCs
{
	public class AntlionGlobal : GlobalNPC
	{
		public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
		{
			if (npc.type == NPCID.Antlion)
			{
				int myItemType = ModContent.ItemType<CitrineOres>(); 
				npcLoot.Add(ItemDropRule.Common(myItemType, 2, 2, 6)); 
			}
		}
	}
}