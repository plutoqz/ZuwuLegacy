using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Tiles
{
    public class GoldVeinBrick : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;

            MineResist = 2f;
            MinPick = 50;

            AddMapEntry(new Color(140, 45, 35));
        }
    }
}

