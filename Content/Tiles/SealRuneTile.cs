using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Tiles
{
    public class SealRuneTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;

            MineResist = 2.5f;
            MinPick = 50;

            AddMapEntry(new Color(180, 145, 55));
        }
    }
}

