using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.Localization;
using ZuwuLegacy.Common.Systems;
using ZuwuLegacy.Content.NPCs;

namespace ZuwuLegacy.Content.Tiles
{
    public class TangSealCore : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = true;

            TileObjectData.newTile.Width = 2;
            TileObjectData.newTile.Height = 2;
            TileObjectData.newTile.CoordinateWidth = 16;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16 };
            TileObjectData.newTile.CoordinatePadding = 2;
            TileObjectData.newTile.Origin = Point16.Zero;
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.DrawYOffset = 2;
            TileObjectData.addTile(Type);

            MineResist = 3f;
            MinPick = 50;

            AddMapEntry(new Color(195, 60, 40), Language.GetText("Mods.ZuwuLegacy.Tiles.TangSealCore.MapEntry"));
            DustType = DustID.GoldCoin;
        }

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            r = 0.7f;
            g = 0.5f;
            b = 0.15f;
        }

        public override void RandomUpdate(int i, int j)
        {
            if (Main.rand.NextBool(10))
            {
                Dust dust = Dust.NewDustDirect(
                    new Vector2(i * 16, j * 16), 32, 32,
                    DustID.GoldCoin, 0f, -0.5f, 100, default, 0.8f);
                dust.noGravity = true;
                dust.velocity *= 0.2f;
            }
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            int originX = i - (frameX / 18);
            int originY = j - (frameY / 18);

            if (TangRelicWorld.downedPrologueBoss)
                return;

            int worldX = originX * 16 + 16;
            int worldY = originY * 16 + 16;

            SpawnBoss(worldX, worldY);
        }

        private static void SpawnBoss(int worldX, int worldY)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;

            int bossType = ModContent.NPCType<PrologueBoss>();
            int npcIndex = NPC.NewNPC(
                WorldGen.GetItemSource_FromTileBreak((worldX - 16) / 16, (worldY - 32) / 16),
                worldX, worldY, bossType);

            if (npcIndex >= 0 && npcIndex < Main.maxNPCs)
            {
                NPC boss = Main.npc[npcIndex];
                boss.ai[2] = worldX;
                boss.ai[3] = worldY;
                boss.ai[0] = 5;
                boss.ai[1] = 0;
                boss.localAI[0] = 120;
                boss.localAI[1] = 180;
                boss.localAI[2] = 300;

                if (Main.netMode != NetmodeID.Server)
                {
                    Main.NewText(Language.GetTextValue("Mods.ZuwuLegacy.Misc.SealCoreBreak"), 255, 200, 50);
                    Main.NewText(Language.GetTextValue("Mods.ZuwuLegacy.Misc.PrologueBossSpawn"), 255, 100, 50);
                }
            }
        }
    }
}

