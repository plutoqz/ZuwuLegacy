# 开发验证与踩坑记录

本文记录实际进游戏验证时发现的问题、对应结论和后续约定。它不是路线设计文档，而是防止重复踩坑的工程记录。

## 1. tModLoader 源码模组路径

- 源码模组目录使用：`C:\Users\Lenovo\Documents\my games\Terraria\tModLoader\ModSources`
- 当前仓库通过 Junction 链接到：`C:\Users\Lenovo\Documents\my games\Terraria\tModLoader\ModSources\ZuwuLegacy`
- 实际目标目录是：`E:\code\ZuwuLegacy`
- 若 tModLoader 的模组列表看不到源码模组，先检查 `build.txt`、`.csproj` 和是否成功构建出 `.tmod`。

当前项目已补充 `ZuwuLegacy.csproj`，用于新版 tModLoader 源码构建链路识别。

## 2. 构建与打包

本机可用的命令行打包方式：

```powershell
& 'E:\SteamLibrary\steamapps\common\tModLoader\dotnet\dotnet.exe' 'E:\SteamLibrary\steamapps\common\tModLoader\tModLoader.dll' -build 'E:\code\ZuwuLegacy'
```

输出包位置：

```text
C:\Users\Lenovo\Documents\my games\Terraria\tModLoader\Mods\ZuwuLegacy.tmod
```

注意：
- tModLoader 自带的 `dotnet` 是运行时，不是完整 SDK，不能直接当 `dotnet build` 用。
- 如果 tModLoader 正在运行并加载了本模组，命令行打包会因为 `.tmod` 文件被占用失败。
- 出现 `Please close tModLoader or disable the mod in-game to build mods directly` 时，关闭 tModLoader 后重新打包。

## 3. 世界生成验证

唐朝遗迹世界生成曾经没有执行，原因是代码只查找旧的世界生成 pass 名称 `"Chests"`。当前 tModLoader 的实际流程中，宝箱、剑冢、营地等在 `"Micro Biomes"` 大 pass 下执行。

约定：
- 新增世界生成 pass 时，不要只依赖单个旧版 pass 名称。
- 优先插入 `"Micro Biomes"` 后；找不到时回退到 `"Final Cleanup"` 前；再找不到则追加到末尾。
- 每个关键结构生成后必须写日志，至少包括结构名和 tile 坐标。

当前唐朝遗迹日志格式：

```text
Tang Relic generated at tile (x, y).
```

## 4. 世界数据保存

曾经出现进世界时报错：

```text
Unable to cast object of type 'System.Int16' to type 'System.Int32'
NBT Deserialization (type=System.Int32,entry=short "tangRelicOriginX" = ...)
```

原因是 `Point16.X/Y` 保存进 `TagCompound` 后是 `short`，读取时用 `GetInt()` 期待 `int`。

约定：
- 写入 `TagCompound` 的世界坐标统一显式转为 `int`。
- 读取旧数据时要兼容 `short` 和 `int`，避免已有测试世界无法加载。

## 5. 多格物体放置

`TangSealCore` 是 2x2 多格物体，不能按普通单格方块只用 `WorldGen.PlaceTile()` 盲放。

约定：
- 多格物体优先使用 `WorldGen.PlaceObject()`。
- 放置前清理目标区域。
- 放置后检查目标 tile 是否实际存在；失败时写日志。
- 多格物体的 `TileObjectData.Origin` 会影响实际占用位置，调试时必须用游戏内验证确认。
- 如果结构物不需要落地，不要直接复制带家具锚点的模板后盲放；应手动设置 `Width`、`Height`、`CoordinateWidth`、`CoordinateHeights`、`CoordinatePadding` 等基础数据，避免继承底部锚点导致世界生成放置失败。

## 6. 方块掉落

自定义方块如果没有对应 `ModItem`，或没有 `RegisterItemDrop()`，挖掉后可能不会掉落任何物品。

约定：
- 可挖掘的自定义地形方块必须有对应物品，或显式注册掉落。
- 装饰/机关类方块如果故意不掉落，应在代码注释中说明。

唐风砖当前使用 `TangBrickItem` 作为掉落与放置物品。

## 7. 游戏内调试入口

当前已有聊天命令：

```text
/tmrelic
```

作用：
- 如果当前世界记录了唐朝遗迹坐标，则传送到遗迹附近。
- 如果没有坐标，则提示该世界没有记录遗迹，需要用最新版重新生成世界。

后续新增结构、Boss 或事件时，应优先添加开发调试入口，避免靠肉眼找、靠运气触发。

## 8. 本地化注意事项

tModLoader 已将当前 `Localization/zh-Hans/*.hjson` 自动改名为 `.legacy`，说明这些文件没有匹配英文模板文件，当前中文文本不会正常加载。

后续需要单独整理本地化结构：
- 补充或调整英文模板文件。
- 恢复 `zh-Hans` 文件加载。
- 确认物品名、方块名、提示文本在游戏中显示中文。

这不影响世界生成，但会影响玩家可见文本。

## 9. 唐朝遗迹当前验证结论

已验证：
- 模组能构建并打包。
- 唐朝遗迹世界生成 pass 能执行。
- 遗迹能生成到世界中。
- 遗迹坐标能写日志。
- `/tmrelic` 能用于定位遗迹。
- 优化后的唐朝遗迹结构可通过命令行新建大世界专家世界验证。

已发现并修复：
- 遗迹生成 pass 插入点错误。
- 世界坐标保存类型错误。
- 多格封印核心放置方式不正确。
- 唐风砖没有掉落物。
- 遗迹房间尺寸计算混用“世界绝对坐标”和“遗迹局部宽度”导致 `WorldGen.genRand.Next()` 收到非正数参数。

仍需继续优化：
- 遗迹当前结构仍偏简单，需要逐步增强建筑层次、装饰、机关和奖励。
- 封印核心破坏召唤 Boss 需要再次进游戏验证。
- 中文本地化文件需要恢复加载。

## 10. 命令行世界生成 smoke test

已验证可以通过 tModLoader server 命令行创建世界并检查唐朝遗迹生成情况。

建议流程：

1. 命令行打包 `ZuwuLegacy.tmod`。
2. 准备独立测试目录：`E:\code\ZuwuLegacy\.tml-test`
3. 在 `.tml-test\Mods` 中放入最新 `ZuwuLegacy.tmod` 和只启用本模组的 `enabled.json`。
4. 使用 server 配置自动创建世界。
5. 从 `E:\SteamLibrary\steamapps\common\tModLoader\tModLoader-Logs\server.log` 读取验证行。

当前测试配置：

```text
world=E:\code\ZuwuLegacy\.tml-test\Worlds\worldgen_smoke.wld
autocreate=3
worldname=worldgen_smoke
seed=ZuwuLegacySmoke002
difficulty=1
maxplayers=1
port=7788
language=zh-Hans
upnp=0
```

启动命令：

```powershell
& 'E:\SteamLibrary\steamapps\common\tModLoader\dotnet\dotnet.exe' 'E:\SteamLibrary\steamapps\common\tModLoader\tModLoader.dll' -server -nosteam -tmlsavedirectory 'E:\code\ZuwuLegacy\.tml-test' -config 'E:\code\ZuwuLegacy\.tml-test\serverconfig.txt'
```

server 在世界生成后会继续常驻等待连接；自动测试时可在世界文件生成和日志验证完成后终止进程。

最近一次通过日志：

```text
Tang Relic generated at tile (4598, 463).
Tang Relic validation: PASS | bricks=432(cracked=124,gold=25) pillars=56 runes=4 core=4/4 walls=2510(mural=56,rune=0,cracked=152) furniture=8(lanterns=1,vines=4,weeds=1,rubble=2) pots=20
```

备注：
- headless server 可能出现 `System.IO.IOException: 句柄无效`，来源是没有真实控制台时 `Console.Clear()` 失败；只要世界文件生成且验证行 PASS，可暂时视为非阻断警告。
- 第一次自动测试曾出现 `walls=0`，原因是放背景墙前没有清理天然墙；已通过 `WorldGen.KillWall()` 后再 `WorldGen.PlaceWall()` 修复。
- 结构生成器内部统一使用绝对坐标计算边界，例如 `rightX = x + RelicWidth` 后用 `rightX - roomX` 计算宽度。不要写 `RelicWidth - innerWallX` 这类把局部宽度和世界 X 坐标混在一起的公式。
- 所有会进入 `WorldGen.genRand.Next(widthOrHeight)` 的尺寸参数，都必须保证大于 0；公共矩形/线段 helper 应对非正尺寸直接 no-op。
- 命令行 smoke test 前必须确认 `.tml-test\Mods\enabled.json` 包含 `"ZuwuLegacy"`。如果该文件是 `[]`，server 会正常生成原版世界，但不会加载本模组，不能作为遗迹验证依据。
- `.tml-test\Mods\ZuwuLegacy.tmod` 必须从真实构建输出复制，文件头应为 `TMOD`。不要用可能带 UTF-8 BOM 的文本写入方式生成或覆盖 `.tmod`。

## Artgen LLM 像素资产候选生成

- 工具目录：`tools/artgen/`
- 默认 manifest：`tools/artgen/manifests/tang_relic_llm_pixels.json`
- 默认输出：`Assets/Source/Concepts/llm-pixels/tang-relic-tileset/<run-id>/`
- 安全规则：只生成候选图和报告，不直接覆盖 `Content/` 下的正式 PNG。

已验证命令：

```powershell
node tools/artgen/make_llm_prompt.js --manifest tools/artgen/manifests/tang_relic_llm_pixels.json --assets TangBrick,WeedTuft --variants 2 --out Assets/Source/Concepts/llm-pixels/prompts/smoke.json
node tools/artgen/validate_pixel_json.js --input tools/artgen/samples/tang_relic_llm_pixels.sample.json
node tools/artgen/render_pixel_json.js --input tools/artgen/samples/tang_relic_llm_pixels.sample.json --run-id sample-smoke
```

验证结果：

- LLM prompt 文件可由 manifest 生成
- 样例 JSON 可通过尺寸与色板校验
- renderer 可生成候选 PNG、`run.json`、`report.md`、`contact_sheet.html`

## 11. 唐朝遗迹倒塌宫殿重构验证

2026-06-22 重构 `Content/Worldgen/TangRelicGenerator.cs`：

- 移除“完整矩形外壳 + 横竖隔墙”的盒子式生成流程。
- 改为“开放空间 + 残墙断檐 + 柱廊 + 封印台 + 坍塌后处理”的宫殿遗址结构。
- 家具放置从固定坐标改为在目标附近搜索可用锚点，避免残墙随机缺口导致灯和陶罐放置失败。
- `TangBrick` / `CrackedTangBrick` 关闭 `Main.tileMergeDirt`，避免人造宫殿砖和天然土石融合后失去实体边界。

构建验证：

```text
tModLoader -build E:\code\ZuwuLegacy
Compilation finished with 0 errors and 0 warnings
```

世界生成 smoke test：

```text
seed=ZuwuLegacySmoke002
Tang Relic generated at tile (4598, 463).
Tang Relic validation: PASS | bricks=375(cracked=184,gold=39) pillars=72 runes=4 core=4/4 walls=1461(mural=47,rune=91,cracked=375) furniture=37(lanterns=4,vines=17,weeds=3,rubble=13) pots=20
```

第二组不同 seed 验证：

```text
seed=ZuwuLegacySmokeRuinedPalace003
Tang Relic generated at tile (3602, 398).
Tang Relic validation: PASS | bricks=366(cracked=174,gold=44) pillars=68 runes=4 core=4/4 walls=1504(mural=46,rune=90,cracked=423) furniture=42(lanterns=4,vines=19,weeds=1,rubble=18) pots=20
```

## 12. 唐朝遗迹宫殿轮廓与地下位置修正

2026-06-23 根据游戏内截图反馈继续修正：

- 截图问题：遗迹已不是盒子，但仍不像宫殿；缺少可一眼识别的重檐屋顶、主轴、柱阵和台基。
- 截图问题：遗迹生成在地表世界树上，而不是地下。
- 截图问题：实体砖、背景墙、柱子和金纹砖层级不清，整体像红色拼贴块。

修复内容：

- 位置选择改为基于局部地表向下 `130~260` 格，且候选区域必须有足够实心块、不能有过高空气比例，并排除树干、叶块、活木、生命木等树结构。
- 在随机残破前先生成清晰宫殿骨架：重檐屋顶、对称柱阵、主殿横梁、台基和前阶。
- 保留坍塌后处理，但让破损叠加在宫殿骨架上，而不是由随机碎块决定整体形状。
- 重绘唐朝遗迹核心 tileset：`TangBrick`、`CrackedTangBrick`、`GoldVeinBrick`、`TangPillar`、`TangBrickWall`、`CrackedStoneWall`、`SealRuneWall`、`MuralWall`，让实体块更亮且有边，背景墙更暗更退后。

构建验证：

```text
tModLoader -build E:\code\ZuwuLegacy
Compilation finished with 0 errors and 0 warnings
```

世界生成 smoke test：

```text
seed=ZuwuLegacyPalaceFinal006
Tang Relic generated at tile (3657, 701).
Tang Relic validation: PASS | bricks=666(cracked=328,gold=96) pillars=141 runes=6 core=4/4 walls=1495(mural=43,rune=76,cracked=391) furniture=41(lanterns=4,vines=18,weeds=5,rubble=14) pots=44
```

## 13. StructureHelper 工具链一阶段接入

2026-06-23 根据游戏内截图复盘，确认唐朝遗迹主体宫殿不适合继续用纯程序化碎块生成表达。

一阶段目标：先打通工具链和工程边界，不强制引入 StructureHelper 硬依赖。

已完成：

- 新增 `Structures/TangRelic/README.md`，定义 StructureHelper 模板目录、命名、尺寸和封印核心偏移契约。
- 新增 `Common/Worldgen/TangRelicStructureTemplates.cs`，集中维护唐朝遗迹主殿模板清单。
- 新增 `Common/Worldgen/StructureHelperBridge.cs`，集中做 StructureHelper 运行时探测、模板资源检查、StructureHelper 3.x 软依赖反射调用和回退原因记录。
- `Content/Worldgen/TangRelicGenerator.cs` 改为“模板优先、程序化回退”的入口流程。
- 新增 `tools/structurehelper/install_structurehelper.ps1`，下载 StructureHelper 发布版 `.tmod`，校验 SHA256，安装到用户 Mods 目录和 `.tml-test\Mods`，并启用测试环境。
- 新增 `tools/worldgen/run_structurehelper_smoke.ps1`，自动构建本模组、同步 `.tmod` 到 `.tml-test`、启用 `ZuwuLegacy + StructureHelper`，再用 tModLoader server 跑一次世界生成 smoke test。
- 当前仓库尚未提交 `.shstruct`，因此世界生成会记录缺失模板并继续使用程序化遗迹。

本机安装结果：

```text
StructureHelper version=3.1.1
source=https://github.com/ScalarVector1/StructureHelper/releases/download/3.1.1/StructureHelper.tmod
sha256=29ae998124f3bb7ba4d064f74b8bd48962864f211f701b83dcd55ee23c0aa078
userInstall=C:\Users\Lenovo\Documents\My Games\Terraria\tModLoader\Mods\StructureHelper.tmod
testInstall=E:\code\ZuwuLegacy\.tml-test\Mods\StructureHelper.tmod
```

当前模板契约：

```text
Structures/TangRelic/TangPalace_Main_A.shstruct
Structures/TangRelic/TangPalace_Main_B_CollapsedRoof.shstruct
Structures/TangRelic/TangPalace_Main_C_BuriedLeft.shstruct
size=64x40
sealCoreOffset=(+36,+26)
```

验证结果：

```text
tools\worldgen\run_structurehelper_smoke.ps1
Compilation finished with 0 errors and 0 warnings
Selected StructureHelper 3.1.1 for tML 2026.3.3.0 from Local.
Tang Relic using procedural fallback: Missing StructureHelper template asset: Structures/TangRelic/TangPalace_Main_B_CollapsedRoof.shstruct or Structures/TangRelic/TangPalace_Main_B_CollapsedRoof.shmstruct.
Tang Relic validation: PASS | bricks=643(cracked=318,gold=96) pillars=144 runes=6 core=4/4 walls=1475(mural=42,rune=75,cracked=371) furniture=38(lanterns=4,vines=15,weeds=3,rubble=16) pots=20
```

后续步骤：

1. 在游戏内用 StructureHelper 工具搭建并导出上述 `.shstruct` 模板。
2. 将模板文件提交到 `Structures/TangRelic/`。
3. 重新运行 `tools\worldgen\run_structurehelper_smoke.ps1`。
4. 模板存在后，worldgen smoke test 日志应从 `Tang Relic using procedural fallback` 变为 `Tang Relic placed StructureHelper template`。
