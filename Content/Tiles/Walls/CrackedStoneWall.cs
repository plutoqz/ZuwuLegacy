using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Tiles.Walls
{
    public class CrackedStoneWall : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = false; // Not safe for housing ¡ª ruins feel

            AddMapEntry(new Color(65, 58, 55));
        }
    }
}

