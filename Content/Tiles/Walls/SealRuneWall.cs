using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Tiles.Walls
{
    public class SealRuneWall : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;

            AddMapEntry(new Color(130, 45, 40));
        }
    }
}

