using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace ZuwuLegacy.Content.Tiles
{
    public class GuMuCrystal : ModTile
    {
        public override void SetStaticDefaults()
        {
            TileID.Sets.Ore[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 260;
            Main.tileShine2[Type] = true;
            Main.tileShine[Type] = 900;
            Main.tileMergeDirt[Type] = true;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(100, 180, 80), name);

            DustType = DustID.Grass;
            HitSound = SoundID.Tink;
            MineResist = 2f;
            MinPick = 55;
        }
    }
}
