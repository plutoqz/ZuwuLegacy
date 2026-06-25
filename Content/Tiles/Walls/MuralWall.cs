using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Tiles.Walls
{
    public class MuralWall : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;

            AddMapEntry(new Color(45, 85, 110));
        }
    }
}

