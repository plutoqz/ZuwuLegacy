using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items{public class ShouJiangTrophy:ModItem{public override void SetStaticDefaults(){Item.ResearchUnlockCount=1;}public override void SetDefaults(){Item.width=30;Item.height=30;Item.maxStack=1;Item.value=Item.buyPrice(2,0,0,0);Item.rare=ItemRarityID.Orange;Item.createTile=TileID.BossTrophy;Item.placeStyle=2;}}}
