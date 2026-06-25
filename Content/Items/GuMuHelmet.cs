using Terraria;using Terraria.ID;using Terraria.ModLoader;
namespace ZuwuLegacy.Content.Items
{
    [AutoloadEquip(EquipType.Head)]
    public class GuMuHelmet : ModItem
    {
        public override void SetStaticDefaults() { Item.ResearchUnlockCount = 1; }
        public override void SetDefaults() { Item.width=24;Item.height=22;Item.defense=6;Item.value=Item.sellPrice(0,0,70,0);Item.rare=ItemRarityID.Green; }
        public override void UpdateEquip(Player p) { p.GetDamage(DamageClass.Melee)+=0.07f; }
        public override bool IsArmorSet(Item h,Item b,Item l)=>b.type==ModContent.ItemType<GuMuChestplate>()&&l.type==ModContent.ItemType<GuMuLeggings>();
        public override void UpdateArmorSet(Player p){p.setBonus="�?5秒自动回�?HP（脱�?秒一次）";p.GetModPlayer<GuMuSetBonusPlayer>().hasSet=true;}
        public override void AddRecipes(){Recipe r=CreateRecipe();r.AddIngredient(ModContent.ItemType<GuMuBar>(),8);r.AddIngredient(ModContent.ItemType<GouMangSprout>(),2);r.AddTile(TileID.Anvils);r.Register();}
    }
    public class GuMuSetBonusPlayer:ModPlayer
    {
        public bool hasSet;private int timer;
        public override void ResetEffects(){hasSet=false;}
        public override void PostUpdate()
        {
            if(!hasSet)return;timer++;
            int interval=Player.velocity.Length()<1f?300:900;
            if(timer>=interval){timer=0;Player.HealEffect(5);Player.statLife=System.Math.Min(Player.statLife+5,Player.statLifeMax2);}
        }
    }
}
