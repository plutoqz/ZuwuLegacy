using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Tiles.Walls
{
    public class TangBrickWall : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;

            AddMapEntry(new Color(110, 80, 55));
        }
    }
}

