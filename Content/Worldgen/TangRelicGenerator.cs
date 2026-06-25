using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using ZuwuLegacy.Common.Systems;
using ZuwuLegacy.Common.Worldgen;
using ZuwuLegacy.Content.Tiles;
using ZuwuLegacy.Content.Tiles.Furniture;
using ZuwuLegacy.Content.Tiles.Walls;

namespace ZuwuLegacy.Content.Worldgen
{
    public static class TangRelicGenerator
    {
        // Overall relic footprint. The generated palace deliberately does not fill this
        // rectangle; it uses the footprint as a staging area for broken palace fragments.
        private const int RelicWidth = 48;
        private const int RelicHeight = 55;
        private const int CorridorWidth = 3;
        private const int CorridorMinLength = 12;
        private const int CorridorMaxLength = 25;
        private const int MinDepthBelowSurface = 130;
        private const int MaxDepthBelowSurface = 260;

        public static int FallbackRelicWidth => RelicWidth;
        public static int FallbackRelicHeight => RelicHeight;

        // Cached tile/wall types
        private static int _brick;
        private static int _crackedBrick;
        private static int _goldVein;
        private static int _pillar;
        private static int _sealRuneTile;
        private static int _sealCore;
        private static int _wallBrick;
        private static int _wallMural;
        private static int _wallSealRune;
        private static int _wallCrackedStone;
        private static int _lantern;
        private static int _deadVine;
        private static int _weedTuft;
        private static int _rubblePile;

        private static int _startX;
        private static int _startY;

        public static void Generate(GenerationProgress progress, GameConfiguration configuration)
        {
            progress.Message = "\u6b63\u5728\u751f\u6210\u5510\u671d\u9057\u8ff9\u2026\u2026";

            CacheTileTypes();

            int spawnX = Main.spawnTileX;
            int targetX = 0;
            int targetY = 0;
            bool foundLocation = false;

            for (int attempt = 0; attempt < 80; attempt++)
            {
                int candidateX = spawnX + (WorldGen.genRand.NextBool() ? 1 : -1) * WorldGen.genRand.Next(260, 680);
                candidateX = (int)MathHelper.Clamp(candidateX, RelicWidth + CorridorMaxLength + 30, Main.maxTilesX - RelicWidth - 30);

                int localSurface = FindLocalSurfaceY(candidateX);
                int candidateY = localSurface + WorldGen.genRand.Next(MinDepthBelowSurface, MaxDepthBelowSurface + 1);
                candidateY = (int)MathHelper.Clamp(candidateY, (int)Main.worldSurface + 80, Main.maxTilesY - RelicHeight - 120);

                if (!IsLocationValid(candidateX, candidateY))
                    continue;

                targetX = candidateX;
                targetY = candidateY;
                foundLocation = true;
                break;
            }

            if (!foundLocation)
            {
                targetX = (int)MathHelper.Clamp(spawnX + 420, RelicWidth + CorridorMaxLength + 30, Main.maxTilesX - RelicWidth - 30);
                targetY = (int)MathHelper.Clamp((int)Main.worldSurface + 180, (int)Main.worldSurface + 100, Main.maxTilesY - RelicHeight - 120);
                ModContent.GetInstance<ZuwuLegacy>().Logger.Warn($"Tang Relic location search fell back to tile ({targetX}, {targetY}).");
            }

            _startX = targetX;
            _startY = targetY;
            BuildRelicWithTemplateFallback();
            TangRelicWorld.tangRelicOrigin = new Point16(_startX, _startY);
            ModContent.GetInstance<ZuwuLegacy>().Logger.Info($"Tang Relic generated at tile ({_startX}, {_startY}).");
            ValidateRelic();
        }

        private static void CacheTileTypes()
        {
            _brick = ModContent.TileType<TangBrick>();
            _crackedBrick = ModContent.TileType<CrackedTangBrick>();
            _goldVein = ModContent.TileType<GoldVeinBrick>();
            _pillar = ModContent.TileType<TangPillar>();
            _sealRuneTile = ModContent.TileType<SealRuneTile>();
            _sealCore = ModContent.TileType<TangSealCore>();
            _wallBrick = ModContent.WallType<TangBrickWall>();
            _wallMural = ModContent.WallType<MuralWall>();
            _wallSealRune = ModContent.WallType<SealRuneWall>();
            _wallCrackedStone = ModContent.WallType<CrackedStoneWall>();
            _lantern = ModContent.TileType<TangLantern>();
            _deadVine = ModContent.TileType<DeadVine>();
            _weedTuft = ModContent.TileType<WeedTuft>();
            _rubblePile = ModContent.TileType<RubblePile>();
        }

        // =====================================================================
        // Location validation
        // =====================================================================

        private static bool IsLocationValid(int x, int y)
        {
            if (y < (int)Main.worldSurface + 80)
                return false;

            int airCount = 0;
            int solidCount = 0;
            int treeLikeCount = 0;
            int checkedCount = 0;

            for (int i = x - CorridorMaxLength - 4; i < x + RelicWidth + 4; i += 4)
            {
                for (int j = y - 6; j < y + RelicHeight + 6; j += 4)
                {
                    if (i < 0 || i >= Main.maxTilesX || j < 0 || j >= Main.maxTilesY)
                        return false;
                    Tile tile = Framing.GetTileSafely(i, j);
                    checkedCount++;
                    if (tile.HasTile &&
                        (Main.tileDungeon[tile.TileType] ||
                         tile.TileType == TileID.LihzahrdBrick ||
                         tile.TileType == TileID.Containers ||
                         tile.TileType == TileID.DemonAltar))
                        return false;

                    if (tile.HasTile && Main.tileSolid[tile.TileType])
                        solidCount++;
                    else
                        airCount++;

                    if (IsTreeOrLeafTile(tile))
                        treeLikeCount++;
                }
            }

            if (checkedCount <= 0)
                return false;

            float airRatio = airCount / (float)checkedCount;
            float solidRatio = solidCount / (float)checkedCount;
            return airRatio <= 0.48f && solidRatio >= 0.38f && treeLikeCount <= 2;
        }

        private static int FindLocalSurfaceY(int x)
        {
            int startY = 40;
            int endY = (int)Main.worldSurface + 120;

            for (int y = startY; y < endY; y++)
            {
                Tile tile = Framing.GetTileSafely(x, y);
                if (tile.HasTile && Main.tileSolid[tile.TileType] && !IsTreeOrLeafTile(tile))
                    return y;
            }

            return (int)Main.worldSurface;
        }

        private static bool IsTreeOrLeafTile(Tile tile)
        {
            if (!tile.HasTile)
                return false;

            int type = tile.TileType;
            if (TileID.Sets.IsATreeTrunk[type])
                return true;

            return type == TileID.Trees ||
                   type == TileID.PalmTree ||
                   type == TileID.LeafBlock ||
                   type == TileID.LivingWood ||
                   type == TileID.LivingMahogany ||
                   type == TileID.LivingMahoganyLeaves;
        }

        // =====================================================================
        // Orchestrator
        // =====================================================================

        private static void BuildRelicWithTemplateFallback()
        {
            TangRelicStructureTemplate template = TangRelicStructureTemplates.PickMainPalace();
            Point16 topLeft = new(_startX, _startY);

            if (StructureHelperBridge.TryPlaceStructure(template, topLeft, ModContent.GetInstance<ZuwuLegacy>(), out string reason))
            {
                int coreX = _startX + template.CoreOffset.X;
                int coreY = _startY + template.CoreOffset.Y;
                BuildSealSanctum(coreX, coreY);
                FixFrames(_startX - 4, _startY - 4, template.Size.X + 8, template.Size.Y + 8);
                ModContent.GetInstance<ZuwuLegacy>().Logger.Info($"Tang Relic placed StructureHelper template '{template.Key}' at tile ({_startX}, {_startY}).");
                return;
            }

            ModContent.GetInstance<ZuwuLegacy>().Logger.Info($"Tang Relic using procedural fallback: {reason}");
            BuildRelic();
        }

        private static void BuildRelic()
        {
            int x = _startX;
            int y = _startY;
            int corridorLength = WorldGen.genRand.Next(CorridorMinLength, CorridorMaxLength + 1);

            // The open spaces overlap slightly so the player reads the relic as one collapsed
            // palace rather than a set of separated box rooms.
            ClearPalaceSpace(x, y);
            PlacePalaceBackWalls(x, y);

            BuildReadablePalaceFrame(x, y);
            BuildPalaceSilhouette(x, y);
            BuildCollapsedEntrance(x, y + 33, corridorLength);
            BuildFrontHall(x + 4, y + 27, 17, 15);
            BuildGrandHall(x + 16, y + 13, 29, 32);
            BuildMuralChamber(x + 7, y + 9, 15, 12);
            BuildOreChamber(x + 34, y + 8, 10, 11);
            BuildHiddenCollapsedCell(x + 30, y + 42, 13, 8);

            // Weather the stonework before placing interactive and fragile objects.
            ApplyDecayPass(x, y);

            int coreCX = x + 30;
            int coreCY = y + 29;
            BuildSealSanctum(coreCX, coreCY);

            ScatterRubbleAndVines(x, y);
            PlaceLanterns(x, y);
            PlacePots(x, y);
            PlaceOreInSideRoom(x + 35, y + 12, 8, 7);

            FixFrames(x - corridorLength - 3, y - 2, RelicWidth + corridorLength + 6, RelicHeight + 5);
        }

        // =====================================================================
        // Palace spaces and background walls
        // =====================================================================

        private static void ClearPalaceSpace(int x, int y)
        {
            ClearRoughRect(x + 4, y + 27, 18, 15, true);   // front hall
            ClearRoughRect(x + 15, y + 14, 31, 31, true);  // main hall
            ClearRoughRect(x + 7, y + 9, 16, 12, true);    // mural side chamber
            ClearRoughRect(x + 34, y + 8, 11, 11, true);   // ore side chamber
            ClearRoughRect(x + 30, y + 42, 14, 8, true);   // collapsed lower cell
            ClearRect(x + 18, y + 28, 7, 8);               // open passage to main hall
        }

        private static void PlacePalaceBackWalls(int x, int y)
        {
            PlaceRoughWallRect(x + 4, y + 27, 18, 15, _wallBrick, true);
            PlaceRoughWallRect(x + 15, y + 14, 31, 31, _wallBrick, true);
            PlaceRoughWallRect(x + 7, y + 9, 16, 12, _wallBrick, true);
            PlaceRoughWallRect(x + 34, y + 8, 11, 11, _wallBrick, true);
            PlaceRoughWallRect(x + 30, y + 42, 14, 8, _wallCrackedStone, true);

            // Narrative wall patches. These are intentionally local focal points,
            // not full-room wallpaper.
            PlaceWallPatch(x + 9, y + 12, 9, 5, _wallMural, 0.18f);
            PlaceWallPatch(x + 26, y + 24, 11, 9, _wallSealRune, 0.08f);
            PlaceWallPatch(x + 33, y + 42, 7, 5, _wallCrackedStone, 0.25f);
        }

        // =====================================================================
        // Palace fragments
        // =====================================================================

        private static void BuildReadablePalaceFrame(int x, int y)
        {
            int centerX = x + RelicWidth / 2;

            // Main stepped roof. This is the first-read palace silhouette; later
            // decay removes chunks without erasing the tiered form.
            PlaceEaveSpan(x + 13, y + 5, 23, 0.06f);
            PlaceEaveSpan(x + 10, y + 8, 29, 0.08f);
            PlaceEaveSpan(x + 7, y + 11, 35, 0.10f);
            PlaceEaveSpan(x + 12, y + 14, 25, 0.12f);

            PlaceHorizLine(centerX - 4, y + 2, 8, _crackedBrick);
            PlaceHorizLine(centerX - 6, y + 3, 12, _crackedBrick);
            PlaceHorizLine(centerX - 8, y + 4, 16, _crackedBrick);

            // Clear the hall under the roof after building the silhouette, so the
            // roof reads as architecture instead of a filled mass.
            ClearRect(x + 12, y + 15, 25, 12);
            PlaceWallPatch(x + 14, y + 16, 21, 10, _wallBrick, 0.04f);

            // Palace base and front stair: horizontal, stable shapes that say
            // "building" even after the ruin pass.
            PlaceHorizLine(x + 8, y + 41, 32, _goldVein);
            PlaceHorizLine(x + 10, y + 42, 28, _brick);
            PlaceHorizLine(x + 13, y + 43, 22, _brick);
            PlaceHorizLine(centerX - 7, y + 44, 14, _goldVein);
            PlaceHorizLine(centerX - 5, y + 45, 10, _goldVein);
            PlaceHorizLine(centerX - 3, y + 46, 6, _goldVein);

            // Symmetric column rhythm. Broken details are added later, but these
            // verticals give the ruin a palace facade instead of random red mass.
            BuildFacadeColumn(x + 11, y + 17, 23, false);
            BuildFacadeColumn(x + 18, y + 17, 24, false);
            BuildFacadeColumn(x + 30, y + 17, 24, false);
            BuildFacadeColumn(x + 37, y + 17, 23, false);
            BuildFacadeColumn(x + 24, y + 20, 21, true);

            PlaceBrokenHorizLine(x + 10, y + 16, 29, 1, 0.08f, 0.18f);
            PlaceBrokenHorizLine(x + 10, y + 27, 29, 1, 0.12f, 0.22f);

            // Side wings are smaller and more damaged, but still aligned to the main hall.
            PlaceEaveSpan(x + 4, y + 18, 14, 0.22f);
            PlaceEaveSpan(x + 34, y + 18, 12, 0.22f);
            PlaceBrokenVertLine(x + 5, y + 20, 17, 1, 0.22f, 0.34f);
            PlaceBrokenVertLine(x + 43, y + 20, 16, 1, 0.26f, 0.36f);
        }

        private static void BuildPalaceSilhouette(int x, int y)
        {
            // Broken upper roof/eaves. Multiple separated spans sell the palace scale
            // without recreating a continuous rectangular lid.
            PlaceBrokenHorizLine(x + 4, y + 7, 9, 1, 0.18f, 0.35f);
            PlaceBrokenHorizLine(x + 38, y + 8, 8, 1, 0.16f, 0.30f);
            PlaceBrokenHorizLine(x + 6, y + 13, 10, 1, 0.10f, 0.35f);
            PlaceBrokenHorizLine(x + 35, y + 13, 10, 1, 0.12f, 0.30f);

            // Remaining exterior wall fragments.
            PlaceBrokenVertLine(x + 3, y + 21, 21, 2, 0.18f, 0.45f);
            PlaceBrokenVertLine(x + 45, y + 13, 17, 2, 0.20f, 0.35f);
            PlaceBrokenVertLine(x + 44, y + 34, 12, 2, 0.24f, 0.50f);
            PlaceBrokenHorizLine(x + 22, y + 45, 22, 2, 0.22f, 0.40f);

            // Side chamber partial walls. These do not close into perfect boxes.
            PlaceBrokenVertLine(x + 7, y + 10, 10, 1, 0.18f, 0.35f);
            PlaceBrokenVertLine(x + 22, y + 10, 7, 1, 0.30f, 0.35f);
            PlaceBrokenHorizLine(x + 8, y + 20, 12, 1, 0.12f, 0.30f);

            PlaceBrokenVertLine(x + 34, y + 9, 10, 1, 0.16f, 0.35f);
            PlaceBrokenVertLine(x + 44, y + 8, 9, 1, 0.28f, 0.40f);
            PlaceBrokenHorizLine(x + 35, y + 18, 9, 1, 0.12f, 0.30f);

            // A few fallen roof blocks and broken lintels.
            PlaceRubbleStoneMass(x + 14, y + 22, 8, 4, 0.55f);
            PlaceRubbleStoneMass(x + 38, y + 28, 7, 5, 0.50f);
            PlaceRubbleStoneMass(x + 25, y + 46, 10, 4, 0.48f);
        }

        private static void PlaceEaveSpan(int startX, int y, int width, float gapChance)
        {
            if (width <= 0)
                return;

            for (int i = startX; i < startX + width; i++)
            {
                bool edge = i == startX || i == startX + width - 1;
                if (!edge && WorldGen.genRand.NextFloat() < gapChance)
                    continue;

                int tileType = WorldGen.genRand.NextFloat() < 0.72f ? _crackedBrick : _brick;
                SetTile(i, y, tileType);
                if ((i - startX) % 5 == 0 || edge)
                    SetTile(i, y + 1, _goldVein);
            }
        }

        private static void BuildFacadeColumn(int x, int y, int height, bool cracked)
        {
            int type = cracked ? _crackedBrick : _pillar;
            PlaceHorizLine(x - 1, y - 1, 3, _goldVein);
            for (int j = y; j < y + height; j++)
                SetTile(x, j, type);
            PlaceHorizLine(x - 1, y + height, 3, _goldVein);
        }

        private static void BuildCollapsedEntrance(int relX, int centerY, int length)
        {
            int top = centerY - 1;
            int left = relX - length;

            for (int i = left; i <= relX + 4; i++)
            {
                int progress = i - left;
                int floorY = centerY + 2 + progress / 9;
                if (i > relX - 3)
                    floorY = centerY + 3;

                SetTile(i, floorY, WorldGen.genRand.NextFloat() < 0.65f ? _crackedBrick : _brick);
                if (WorldGen.genRand.NextBool(3))
                    SetTile(i, floorY + 1, _crackedBrick);

                if (WorldGen.genRand.NextFloat() < 0.78f)
                {
                    int ceilingY = top - WorldGen.genRand.Next(0, 2);
                    SetTile(i, ceilingY, WorldGen.genRand.NextFloat() < 0.70f ? _crackedBrick : _brick);
                }

                for (int j = top; j <= floorY - 1; j++)
                {
                    KillTile(i, j);
                    SetWall(i, j, _wallCrackedStone);
                }
            }

            // Entrance tear in the remaining left wall.
            ClearRect(relX - 1, top, 4, 6);
            PlaceBrokenVertLine(relX + 3, top - 2, 10, 1, 0.28f, 0.60f);

            for (int r = 0; r < WorldGen.genRand.Next(3, 6); r++)
            {
                int rx = left + WorldGen.genRand.Next(2, 7);
                PlaceFloorObject(rx, centerY + 2, _rubblePile);
            }
            for (int r = 0; r < WorldGen.genRand.Next(3, 6); r++)
            {
                int rx = relX - 2 + WorldGen.genRand.Next(0, 7);
                PlaceFloorObject(rx, centerY + 3, _rubblePile);
            }
            for (int v = 0; v < WorldGen.genRand.Next(3, 7); v++)
            {
                int vx = left + 2 + WorldGen.genRand.Next(length);
                PlaceCeilingObject(vx, top - 1, _deadVine);
            }
        }

        private static void BuildFrontHall(int x, int y, int w, int h)
        {
            int floorY = y + h - 2;
            PlaceUnevenFloor(x, x + w, floorY, 0.15f);

            // Descending steps toward the main hall.
            PlaceHorizLine(x + w - 4, floorY - 1, 5, _brick);
            PlaceHorizLine(x + w - 2, floorY - 2, 5, _brick);
            PlaceHorizLine(x + w, floorY - 3, 4, _brick);

            PlaceBrokenVertLine(x, y + 2, h - 4, 1, 0.25f, 0.45f);
            PlaceBrokenHorizLine(x + 2, y + 2, w - 2, 1, 0.22f, 0.40f);

            // Low broken divider rather than a full interior wall.
            PlaceBrokenVertLine(x + w, y + 5, 8, 1, 0.42f, 0.55f);
        }

        private static void BuildGrandHall(int x, int y, int w, int h)
        {
            int floorY = y + h - 3;
            for (int i = x + 1; i < x + w - 1; i++)
            {
                int tileType = WorldGen.genRand.NextFloat() < 0.68f ? _goldVein : _brick;
                SetTile(i, floorY + WorldGen.genRand.Next(-1, 1), tileType);
                if (WorldGen.genRand.NextFloat() < 0.28f)
                    SetTile(i, floorY + 1, _crackedBrick);
            }

            // Main palace columns. Some are intact, some are visibly snapped.
            BuildColumn(x + 5, y + 10, 16, false);
            BuildColumn(x + 22, y + 9, 17, false);
            BuildColumn(x + 8, y + 23, 11, true);
            BuildColumn(x + 25, y + 22, 13, true);

            PlaceBrokenHorizLine(x + 3, y + 8, 12, 1, 0.12f, 0.28f);
            PlaceBrokenHorizLine(x + 18, y + 8, 11, 1, 0.16f, 0.32f);
            PlaceBrokenHorizLine(x + 4, y + 22, 10, 1, 0.22f, 0.36f);
            PlaceBrokenHorizLine(x + 20, y + 21, 10, 1, 0.18f, 0.32f);

            // Entrance stair into the hall.
            PlaceHorizLine(x - 2, y + 19, 4, _brick);
            PlaceHorizLine(x - 1, y + 20, 5, _brick);
            PlaceHorizLine(x, y + 21, 5, _goldVein);
        }

        private static void BuildMuralChamber(int x, int y, int w, int h)
        {
            PlaceUnevenFloor(x + 1, x + w - 1, y + h - 1, 0.25f);
            PlaceBrokenHorizLine(x + 2, y + 1, w - 3, 1, 0.28f, 0.45f);
            PlaceBrokenVertLine(x, y + 2, h - 2, 1, 0.22f, 0.45f);
            PlaceWallPatch(x + 3, y + 3, w - 6, 4, _wallMural, 0.12f);
        }

        private static void BuildOreChamber(int x, int y, int w, int h)
        {
            PlaceUnevenFloor(x + 1, x + w - 1, y + h - 1, 0.20f);
            PlaceBrokenHorizLine(x + 1, y + 1, w - 1, 1, 0.20f, 0.35f);
            PlaceBrokenVertLine(x + w - 1, y + 2, h - 3, 1, 0.35f, 0.50f);
        }

        private static void BuildHiddenCollapsedCell(int x, int y, int w, int h)
        {
            PlaceUnevenFloor(x + 1, x + w - 1, y + h - 1, 0.55f);
            PlaceBrokenHorizLine(x + 1, y + 1, w - 2, 1, 0.45f, 0.70f);
            PlaceBrokenVertLine(x + w - 1, y + 1, h - 2, 1, 0.45f, 0.70f);

            // The broken opening from the main hall.
            ClearRect(x - 1, y + 2, 4, 4);
            PlaceRubbleStoneMass(x + 1, y + 4, w - 2, 3, 0.65f);
        }

        private static void BuildColumn(int x, int y, int height, bool broken)
        {
            int actualHeight = broken ? height - WorldGen.genRand.Next(3, 7) : height;
            PlaceHorizLine(x - 1, y - 1, 3, _pillar);
            for (int j = y; j < y + actualHeight; j++)
                SetTile(x, j, _pillar);

            if (!broken)
            {
                PlaceHorizLine(x - 1, y + actualHeight, 3, _pillar);
                return;
            }

            PlaceHorizLine(x - 1, y + actualHeight, 2, _crackedBrick);
            PlaceRubbleStoneMass(x - 2, y + actualHeight + 2, 5, 3, 0.55f);
        }

        // =====================================================================
        // Seal sanctum and content
        // =====================================================================

        private static void BuildSealSanctum(int cx, int cy)
        {
            // Raised platform below core.
            PlaceHorizLine(cx - 4, cy + 4, 10, _goldVein);
            PlaceHorizLine(cx - 3, cy + 5, 8, _goldVein);
            PlaceHorizLine(cx - 2, cy + 6, 6, _crackedBrick);

            // Small side posts.
            PlaceVertLine(cx - 5, cy + 1, 4, _pillar);
            PlaceVertLine(cx + 6, cy + 1, 4, _pillar);
            PlaceHorizLine(cx - 6, cy, 3, _pillar);
            PlaceHorizLine(cx + 5, cy, 3, _pillar);

            // Seal rune tiles around the core.
            SetTile(cx - 2, cy + 3, _sealRuneTile);
            SetTile(cx + 3, cy + 3, _sealRuneTile);
            SetTile(cx, cy + 2, _sealRuneTile);
            SetTile(cx + 1, cy + 2, _sealRuneTile);
            SetTile(cx, cy + 4, _sealRuneTile);
            SetTile(cx + 1, cy + 4, _sealRuneTile);

            ClearRect(cx, cy, 2, 2);
            WorldGen.PlaceObject(cx, cy, _sealCore, true);

            Tile tile = Framing.GetTileSafely(cx, cy);
            if (!tile.HasTile || tile.TileType != _sealCore)
                ModContent.GetInstance<ZuwuLegacy>().Logger.Warn($"TangSealCore placement failed at tile ({cx}, {cy}).");
        }

        private static void ApplyDecayPass(int x, int y)
        {
            PunchCollapseHole(x + 12, y + 8, 5, 3);
            PunchCollapseHole(x + 41, y + 11, 4, 4);
            PunchCollapseHole(x + 4, y + 34, 3, 5);
            PunchCollapseHole(x + 43, y + 43, 4, 3);

            for (int i = x - CorridorMaxLength - 2; i < x + RelicWidth + 2; i++)
            {
                for (int j = y + 4; j < y + RelicHeight; j++)
                {
                    Tile tile = Framing.GetTileSafely(i, j);
                    if (!tile.HasTile)
                        continue;

                    if (tile.TileType == _brick && WorldGen.genRand.NextFloat() < 0.18f)
                        ReplaceTile(i, j, _crackedBrick);
                    else if (tile.TileType == _goldVein && WorldGen.genRand.NextFloat() < 0.07f)
                        ReplaceTile(i, j, _brick);
                }
            }
        }

        private static void PunchCollapseHole(int cx, int cy, int rx, int ry)
        {
            for (int i = cx - rx; i <= cx + rx; i++)
            {
                for (int j = cy - ry; j <= cy + ry; j++)
                {
                    float nx = (i - cx) / (float)rx;
                    float ny = (j - cy) / (float)ry;
                    if (nx * nx + ny * ny > 1f + WorldGen.genRand.NextFloat(-0.12f, 0.20f))
                        continue;

                    KillTile(i, j);
                    if (WorldGen.genRand.NextFloat() < 0.65f)
                        SetWall(i, j, _wallCrackedStone);
                }
            }
        }

        private static void ScatterRubbleAndVines(int x, int y)
        {
            for (int r = 0; r < WorldGen.genRand.Next(14, 24); r++)
            {
                int rx = x + WorldGen.genRand.Next(4, RelicWidth - 4);
                int floorY = FindFloorY(rx, y + 12, y + RelicHeight - 2);
                if (floorY > 0)
                    PlaceFloorObject(rx, floorY, WorldGen.genRand.NextBool(4) ? _weedTuft : _rubblePile);
            }

            for (int v = 0; v < WorldGen.genRand.Next(10, 18); v++)
            {
                int vx = x + WorldGen.genRand.Next(5, RelicWidth - 4);
                int ceilingY = FindCeilingY(vx, y + 5, y + RelicHeight - 5);
                if (ceilingY > 0)
                    PlaceCeilingObject(vx, ceilingY, _deadVine);
            }
        }

        private static void PlaceLanterns(int x, int y)
        {
            TryPlaceCeilingObjectNear(x + 20, y + 13, 5, 5, _lantern);
            TryPlaceCeilingObjectNear(x + 38, y + 13, 5, 5, _lantern);
            TryPlaceCeilingObjectNear(x + 10, y + 26, 5, 5, _lantern);
            TryPlaceCeilingObjectNear(x + 35, y + 22, 5, 5, _lantern);
        }

        private static void PlacePots(int x, int y)
        {
            TryPlacePotNear(x + 9, y + 40, 5, 6);
            TryPlacePotNear(x + 14, y + 40, 5, 6);
            TryPlacePotNear(x + 11, y + 20, 5, 6);
            TryPlacePotNear(x + 38, y + 18, 5, 6);
            TryPlacePotNear(x + 41, y + 44, 5, 6);
        }

        private static void PlaceOreInSideRoom(int x, int y, int w, int h)
        {
            if (w <= 0 || h <= 0)
            {
                ModContent.GetInstance<ZuwuLegacy>().Logger.Warn(
                    $"Tang Relic skipped ore scattering due to invalid side room area: x={x}, y={y}, w={w}, h={h}.");
                return;
            }

            for (int o = 0; o < WorldGen.genRand.Next(7, 16); o++)
            {
                int ox = x + WorldGen.genRand.Next(w);
                int oy = y + WorldGen.genRand.Next(h);
                if (!Framing.GetTileSafely(ox, oy).HasTile)
                {
                    int oreType = WorldGen.genRand.NextBool() ? TileID.Gold : TileID.Platinum;
                    WorldGen.PlaceTile(ox, oy, oreType, true, true);
                }
            }
        }

        // =====================================================================
        // Utility helpers
        // =====================================================================

        private static void ClearRect(int x, int y, int w, int h)
        {
            if (w <= 0 || h <= 0)
                return;

            for (int i = x; i < x + w; i++)
                for (int j = y; j < y + h; j++)
                    KillTile(i, j);
        }

        private static void ClearRoughRect(int x, int y, int w, int h, bool roughEdges)
        {
            if (w <= 0 || h <= 0)
                return;

            for (int i = x; i < x + w; i++)
            {
                for (int j = y; j < y + h; j++)
                {
                    if (roughEdges && IsRoughCornerOrEdge(i, j, x, y, w, h, 0.35f))
                        continue;

                    KillTile(i, j);
                }
            }
        }

        private static void PlaceRoughWallRect(int x, int y, int w, int h, int wallType, bool roughEdges)
        {
            if (w <= 0 || h <= 0)
                return;

            for (int i = x; i < x + w; i++)
            {
                for (int j = y; j < y + h; j++)
                {
                    if (roughEdges && IsRoughCornerOrEdge(i, j, x, y, w, h, 0.28f))
                        continue;

                    int chosenWall = wallType;
                    if (wallType == _wallBrick && WorldGen.genRand.NextFloat() < 0.10f)
                        chosenWall = _wallCrackedStone;
                    SetWall(i, j, chosenWall);
                }
            }
        }

        private static bool IsRoughCornerOrEdge(int i, int j, int x, int y, int w, int h, float chance)
        {
            bool corner = (i < x + 3 || i >= x + w - 3) && (j < y + 3 || j >= y + h - 3);
            bool edge = i == x || i == x + w - 1 || j == y || j == y + h - 1;
            return (corner && WorldGen.genRand.NextFloat() < chance) ||
                   (edge && WorldGen.genRand.NextFloat() < chance * 0.35f);
        }

        private static void PlaceWallPatch(int x, int y, int w, int h, int wallType, float holeChance)
        {
            if (w <= 0 || h <= 0)
                return;

            for (int i = x; i < x + w; i++)
            {
                for (int j = y; j < y + h; j++)
                {
                    if (WorldGen.genRand.NextFloat() < holeChance)
                        continue;
                    SetWall(i, j, wallType);
                }
            }
        }

        private static void PlaceVertLine(int x, int startY, int height, int tileType)
        {
            if (height <= 0)
                return;

            for (int j = startY; j < startY + height; j++)
                SetTile(x, j, tileType);
        }

        private static void PlaceHorizLine(int startX, int y, int width, int tileType)
        {
            if (width <= 0)
                return;

            for (int i = startX; i < startX + width; i++)
                SetTile(i, y, tileType);
        }

        private static void PlaceBrokenVertLine(int x, int startY, int height, int thickness, float gapChance, float crackedChance)
        {
            if (height <= 0 || thickness <= 0)
                return;

            int gapRun = 0;
            for (int j = startY; j < startY + height; j++)
            {
                if (gapRun > 0)
                {
                    gapRun--;
                    continue;
                }

                if (WorldGen.genRand.NextFloat() < gapChance)
                {
                    gapRun = WorldGen.genRand.Next(1, 3);
                    continue;
                }

                for (int dx = 0; dx < thickness; dx++)
                    SetTile(x + dx, j, WorldGen.genRand.NextFloat() < crackedChance ? _crackedBrick : _brick);
            }
        }

        private static void PlaceBrokenHorizLine(int startX, int y, int width, int thickness, float gapChance, float crackedChance)
        {
            if (width <= 0 || thickness <= 0)
                return;

            int gapRun = 0;
            for (int i = startX; i < startX + width; i++)
            {
                if (gapRun > 0)
                {
                    gapRun--;
                    continue;
                }

                if (WorldGen.genRand.NextFloat() < gapChance)
                {
                    gapRun = WorldGen.genRand.Next(1, 4);
                    continue;
                }

                for (int dy = 0; dy < thickness; dy++)
                    SetTile(i, y + dy, WorldGen.genRand.NextFloat() < crackedChance ? _crackedBrick : _brick);
            }
        }

        private static void PlaceUnevenFloor(int startX, int endX, int baseY, float crackedChance)
        {
            int y = baseY;
            for (int i = startX; i < endX; i++)
            {
                if (WorldGen.genRand.NextBool(7))
                    y = (int)MathHelper.Clamp(y + WorldGen.genRand.Next(-1, 2), baseY - 1, baseY + 1);

                int tileType = WorldGen.genRand.NextFloat() < crackedChance ? _crackedBrick : _brick;
                if (WorldGen.genRand.NextFloat() < 0.20f && crackedChance < 0.35f)
                    tileType = _goldVein;

                SetTile(i, y, tileType);
                if (WorldGen.genRand.NextFloat() < 0.25f)
                    SetTile(i, y + 1, _crackedBrick);
            }
        }

        private static void PlaceRubbleStoneMass(int x, int y, int w, int h, float density)
        {
            if (w <= 0 || h <= 0)
                return;

            for (int i = x; i < x + w; i++)
            {
                for (int j = y; j < y + h; j++)
                {
                    float edgeFade = (i == x || i == x + w - 1 || j == y || j == y + h - 1) ? 0.22f : 0f;
                    if (WorldGen.genRand.NextFloat() < density - edgeFade)
                        SetTile(i, j, WorldGen.genRand.NextFloat() < 0.75f ? _crackedBrick : _brick);
                }
            }
        }

        private static void PlaceFloorObject(int x, int floorY, int tileType)
        {
            int y = floorY - 1;
            if (!IsSolidTile(x, floorY))
                return;

            KillTile(x, y);
            WorldGen.PlaceObject(x, y, tileType, true);
        }

        private static void PlaceCeilingObject(int x, int ceilingY, int tileType)
        {
            int y = ceilingY + 1;
            if (!IsSolidTile(x, ceilingY))
                return;

            KillTile(x, y);
            WorldGen.PlaceObject(x, y, tileType, true);
        }

        private static bool TryPlaceCeilingObjectNear(int centerX, int centerY, int radiusX, int radiusY, int tileType)
        {
            for (int radius = 0; radius <= Math.Max(radiusX, radiusY); radius++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        if (Math.Abs(dx) > radiusX || Math.Abs(dy) > radiusY)
                            continue;
                        if (Math.Abs(dx) != radius && Math.Abs(dy) != radius)
                            continue;

                        int ceilingY = FindCeilingY(centerX + dx, centerY + dy - 3, centerY + dy + 3);
                        if (ceilingY <= 0)
                            continue;

                        int placeY = ceilingY + 1;
                        if (Framing.GetTileSafely(centerX + dx, placeY).HasTile)
                            continue;

                        WorldGen.PlaceObject(centerX + dx, placeY, tileType, true);
                        Tile placed = Framing.GetTileSafely(centerX + dx, placeY);
                        if (placed.HasTile && placed.TileType == tileType)
                            return true;
                    }
                }
            }

            return false;
        }

        private static void TryPlacePotOnFloor(int x, int floorY)
        {
            if (!IsSolidTile(x, floorY))
                return;

            KillTile(x, floorY - 1);
            WorldGen.PlacePot(x, floorY - 1, TileID.Pots, 0);
        }

        private static bool TryPlacePotNear(int centerX, int centerY, int radiusX, int radiusY)
        {
            for (int radius = 0; radius <= Math.Max(radiusX, radiusY); radius++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    for (int dy = -radius; dy <= radius; dy++)
                    {
                        if (Math.Abs(dx) > radiusX || Math.Abs(dy) > radiusY)
                            continue;
                        if (Math.Abs(dx) != radius && Math.Abs(dy) != radius)
                            continue;

                        int x = centerX + dx;
                        int floorY = FindFloorY(x, centerY + dy - 4, centerY + dy + 5);
                        if (floorY <= 0 || !IsSolidTile(x, floorY))
                            continue;

                        int placeY = floorY - 1;
                        if (Framing.GetTileSafely(x, placeY).HasTile)
                            continue;

                        WorldGen.PlacePot(x, placeY, TileID.Pots, 0);
                        Tile placed = Framing.GetTileSafely(x, placeY);
                        if (placed.HasTile && placed.TileType == TileID.Pots)
                            return true;
                    }
                }
            }

            return false;
        }

        private static int FindFloorY(int x, int fromY, int toY)
        {
            for (int y = fromY; y <= toY; y++)
            {
                if (!Framing.GetTileSafely(x, y).HasTile && IsSolidTile(x, y + 1))
                    return y + 1;
            }
            return -1;
        }

        private static int FindCeilingY(int x, int fromY, int toY)
        {
            for (int y = fromY; y <= toY; y++)
            {
                if (IsSolidTile(x, y) && !Framing.GetTileSafely(x, y + 1).HasTile)
                    return y;
            }
            return -1;
        }

        private static bool IsSolidTile(int x, int y)
        {
            if (!WorldGen.InWorld(x, y, 5))
                return false;

            Tile tile = Framing.GetTileSafely(x, y);
            return tile.HasTile && Main.tileSolid[tile.TileType];
        }

        private static void PlaceTileSafe(int x, int y, int tileType)
        {
            if (!Framing.GetTileSafely(x, y).HasTile)
                WorldGen.PlaceTile(x, y, tileType, true, true);
        }

        private static void SetTile(int x, int y, int tileType)
        {
            if (!WorldGen.InWorld(x, y, 5))
                return;

            WorldGen.KillTile(x, y, false, false, true);
            WorldGen.PlaceTile(x, y, tileType, true, true);
        }

        private static void ReplaceTile(int x, int y, int tileType)
        {
            if (!WorldGen.InWorld(x, y, 5))
                return;

            Tile tile = Framing.GetTileSafely(x, y);
            if (!tile.HasTile)
                return;

            WorldGen.KillTile(x, y, false, false, true);
            WorldGen.PlaceTile(x, y, tileType, true, true);
        }

        private static void KillTile(int x, int y)
        {
            if (WorldGen.InWorld(x, y, 5))
                WorldGen.KillTile(x, y, false, false, true);
        }

        private static void SetWall(int x, int y, int wallType)
        {
            if (!WorldGen.InWorld(x, y, 5))
                return;

            WorldGen.KillWall(x, y, false);
            WorldGen.PlaceWall(x, y, wallType, true);
        }

        private static void FixFrames(int x, int y, int w, int h)
        {
            for (int i = x; i < x + w; i++)
                for (int j = y; j < y + h; j++)
                    if (WorldGen.InWorld(i, j, 5))
                        WorldGen.SquareTileFrame(i, j, true);
        }

        // =====================================================================
        // Validation
        // =====================================================================

        private static void ValidateRelic()
        {
            int brickCount = 0;
            int crackedCount = 0;
            int goldVeinCount = 0;
            int pillarCount = 0;
            int sealRuneTileCount = 0;
            int wallBrickCount = 0;
            int wallMuralCount = 0;
            int wallSealRuneCount = 0;
            int wallCrackedStoneCount = 0;
            int lanternCount = 0;
            int vineCount = 0;
            int weedCount = 0;
            int rubbleCount = 0;
            int potCount = 0;
            int coreTiles = 0;

            int startCheckX = _startX - CorridorMaxLength - 2;
            int startCheckY = _startY - 2;
            int checkWidth = RelicWidth + CorridorMaxLength + 4;
            int checkHeight = RelicHeight + 4;

            for (int i = startCheckX; i < startCheckX + checkWidth; i++)
            {
                for (int j = startCheckY; j < startCheckY + checkHeight; j++)
                {
                    Tile tile = Framing.GetTileSafely(i, j);
                    if (tile.HasTile)
                    {
                        int t = tile.TileType;
                        if (t == _brick) brickCount++;
                        else if (t == _crackedBrick) crackedCount++;
                        else if (t == _goldVein) goldVeinCount++;
                        else if (t == _pillar) pillarCount++;
                        else if (t == _sealRuneTile) sealRuneTileCount++;
                        else if (t == _sealCore) coreTiles++;
                        else if (t == _lantern) lanternCount++;
                        else if (t == _deadVine) vineCount++;
                        else if (t == _weedTuft) weedCount++;
                        else if (t == _rubblePile) rubbleCount++;
                        else if (t == TileID.Pots) potCount++;
                    }
                    int w = tile.WallType;
                    if (w == _wallBrick) wallBrickCount++;
                    else if (w == _wallMural) wallMuralCount++;
                    else if (w == _wallSealRune) wallSealRuneCount++;
                    else if (w == _wallCrackedStone) wallCrackedStoneCount++;
                }
            }

            int totalBricks = brickCount + crackedCount + goldVeinCount;
            int totalWalls = wallBrickCount + wallMuralCount + wallSealRuneCount + wallCrackedStoneCount;
            int totalFurniture = lanternCount + vineCount + weedCount + rubbleCount;

            bool pass = coreTiles == 4
                        && totalBricks >= 260
                        && crackedCount >= 45
                        && goldVeinCount >= 18
                        && pillarCount >= 30
                        && sealRuneTileCount >= 4
                        && totalWalls >= 300
                        && wallCrackedStoneCount >= 35
                        && totalFurniture >= 8
                        && potCount >= 2;

            string status = pass ? "PASS" : "FAIL";
            ModContent.GetInstance<ZuwuLegacy>().Logger.Info(
                $"Tang Relic validation: {status} | " +
                $"bricks={totalBricks}(cracked={crackedCount},gold={goldVeinCount}) " +
                $"pillars={pillarCount} runes={sealRuneTileCount} core={coreTiles}/4 " +
                $"walls={totalWalls}(mural={wallMuralCount},rune={wallSealRuneCount},cracked={wallCrackedStoneCount}) " +
                $"furniture={totalFurniture}(lanterns={lanternCount},vines={vineCount},weeds={weedCount},rubble={rubbleCount}) " +
                $"pots={potCount}");
        }
    }
}
