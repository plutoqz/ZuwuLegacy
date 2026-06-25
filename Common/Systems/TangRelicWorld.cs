using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Generation;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.WorldBuilding;
using ZuwuLegacy.Content.Worldgen;

namespace ZuwuLegacy.Common.Systems
{
    public class TangRelicWorld : ModSystem
    {
        public static bool downedPrologueBoss;
        public static bool downedRushou;
        public static bool downedGouMang;
        public static bool downedShouJiang;
        public static Point16 tangRelicOrigin = Point16.NegativeOne;

        public override void OnWorldLoad()
        {
            downedPrologueBoss = false;
            downedRushou = false;
            downedGouMang = false;
            downedShouJiang = false;
            tangRelicOrigin = Point16.NegativeOne;
        }

        public override void OnWorldUnload()
        {
            downedPrologueBoss = false;
            downedRushou = false;
            downedGouMang = false;
            downedShouJiang = false;
            tangRelicOrigin = Point16.NegativeOne;
        }

        public override void SaveWorldData(TagCompound tag)
        {
            if (downedPrologueBoss) tag["downedPrologueBoss"] = true;
            if (downedRushou) tag["downedRushou"] = true;
            if (downedGouMang) tag["downedGouMang"] = true;
            if (downedShouJiang) tag["downedShouJiang"] = true;

            if (tangRelicOrigin != Point16.NegativeOne)
            {
                tag["tangRelicOriginX"] = (int)tangRelicOrigin.X;
                tag["tangRelicOriginY"] = (int)tangRelicOrigin.Y;
            }
        }

        public override void LoadWorldData(TagCompound tag)
        {
            downedPrologueBoss = tag.ContainsKey("downedPrologueBoss") && tag.GetBool("downedPrologueBoss");
            downedRushou = tag.ContainsKey("downedRushou") && tag.GetBool("downedRushou");
            downedGouMang = tag.ContainsKey("downedGouMang") && tag.GetBool("downedGouMang");
            downedShouJiang = tag.ContainsKey("downedShouJiang") && tag.GetBool("downedShouJiang");
            tangRelicOrigin = tag.ContainsKey("tangRelicOriginX") && tag.ContainsKey("tangRelicOriginY")
                ? new Point16(GetSavedInt(tag, "tangRelicOriginX"), GetSavedInt(tag, "tangRelicOriginY"))
                : Point16.NegativeOne;
        }

        private static int GetSavedInt(TagCompound tag, string key)
        {
            object value = tag[key];
            return value switch
            {
                int intValue => intValue,
                short shortValue => shortValue,
                _ => 0
            };
        }

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int insertIndex = tasks.FindIndex(pass => pass.Name.Equals("Micro Biomes"));
            if (insertIndex >= 0) insertIndex++;
            else
            {
                insertIndex = tasks.FindIndex(pass => pass.Name.Equals("Final Cleanup"));
                if (insertIndex < 0) insertIndex = tasks.Count;
            }

            tasks.Insert(insertIndex, new PassLegacy("Tang Relic", TangRelicGenerator.Generate));
            Mod.Logger.Info($"Tang Relic worldgen pass inserted at index {insertIndex}.");

            // 玄金矿生成——在矿石生成阶段之后
            int oreIndex = tasks.FindIndex(pass => pass.Name.Equals("Micro Biomes"));
            if (oreIndex >= 0) oreIndex++;
            else oreIndex = tasks.Count - 1;
            tasks.Insert(oreIndex, new PassLegacy("XuanJin Ore", XuanJinOreGenerator.Generate));
            Mod.Logger.Info($"XuanJin Ore worldgen pass inserted at index {oreIndex}.");
        }
    }
}
