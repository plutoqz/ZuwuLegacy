using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using ZuwuLegacy.Content.Tiles;

namespace ZuwuLegacy.Content.Worldgen
{
    public class GuMuCrystalGenerator : ModSystem
    {
        public override void ModifyWorldGenTasks(System.Collections.Generic.List<GenPass> tasks, ref double totalWeight)
        {
            int idx = tasks.FindIndex(p => p.Name.Equals("Micro Biomes"));
            if (idx >= 0) idx++;
            else idx = tasks.Count - 1;
            tasks.Insert(idx, new PassLegacy("GuMu Crystal", Generate));
        }

        private static void Generate(GenerationProgress progress, GameConfiguration config)
        {
            progress.Message = "生成古木晶簇...";
            for (int i = 0; i < 100; i++)
            {
                int x = WorldGen.genRand.Next(200, Main.maxTilesX - 200);
                int y = WorldGen.genRand.Next((int)Main.rockLayer, Main.maxTilesY - 200);
                int size = WorldGen.genRand.Next(6, 16);
                WorldGen.TileRunner(x, y, size, 1, ModContent.TileType<GuMuCrystal>());
            }
        }
    }
}
