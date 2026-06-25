using Terraria.DataStructures;
using Terraria;

namespace ZuwuLegacy.Common.Worldgen
{
    public readonly struct TangRelicStructureTemplate
    {
        public TangRelicStructureTemplate(string key, string path, Point16 size, Point16 coreOffset)
        {
            Key = key;
            Path = path;
            Size = size;
            CoreOffset = coreOffset;
        }

        public string Key { get; }
        public string Path { get; }
        public Point16 Size { get; }
        public Point16 CoreOffset { get; }
    }

    public static class TangRelicStructureTemplates
    {
        public const string TemplateRoot = "Structures/TangRelic";

        public static readonly TangRelicStructureTemplate[] MainPalace =
        {
            new("main_a", $"{TemplateRoot}/TangPalace_Main_A", new Point16(64, 40), new Point16(36, 26)),
            new("main_b_collapsed_roof", $"{TemplateRoot}/TangPalace_Main_B_CollapsedRoof", new Point16(64, 40), new Point16(36, 26)),
            new("main_c_buried_left", $"{TemplateRoot}/TangPalace_Main_C_BuriedLeft", new Point16(64, 40), new Point16(36, 26)),
        };

        public static TangRelicStructureTemplate PickMainPalace()
        {
            return MainPalace[WorldGen.genRand.Next(MainPalace.Length)];
        }
    }
}
