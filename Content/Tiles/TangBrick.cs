using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using ZuwuLegacy.Content.Items;

namespace ZuwuLegacy.Content.Tiles
{
    public class TangBrick : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = false;

            MineResist = 1.5f;
            MinPick = 35;

            RegisterItemDrop(ModContent.ItemType<TangBrickItem>());
            AddMapEntry(new Color(120, 80, 50));
            DustType = DustID.Stone;
        }
    }
}

