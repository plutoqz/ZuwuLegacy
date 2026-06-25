using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Tiles
{
    public class CrackedTangBrick : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = false;

            MineResist = 1.5f;
            MinPick = 35;

            AddMapEntry(new Color(85, 65, 45));
        }
    }
}

