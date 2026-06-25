using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using System.Collections.Generic;
using ZuwuLegacy.Content.Tiles;

namespace ZuwuLegacy.Content.Worldgen
{
    public class XuanJinOreGenerator : ModSystem
    {
        public static void Generate(GenerationProgress progress, GameConfiguration config)
        {
            progress.Message = "生成玄金矿脉...";

            for (int i = 0; i < 120; i++)
            {
                int x = WorldGen.genRand.Next(200, Main.maxTilesX - 200);
                int y = WorldGen.genRand.Next((int)Main.rockLayer, Main.maxTilesY - 200);

                // 每簇 8~20 块矿�?                int size = WorldGen.genRand.Next(8, 21);
                WorldGen.TileRunner(x, y, size, 1, ModContent.TileType<XuanJinOre>(), false, 0f, 0f, false, true);
            }
        }
    }
}
