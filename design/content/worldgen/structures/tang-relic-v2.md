# 唐朝遗迹 v2：损毁宫殿可探索场景

> 本文档是唐朝遗迹从「可生成结构」升级为「可探索场景」的**设计总纲**。
> 实现前先通读本文档；实现过程中如有偏离，需回本文档同步修正。

---

## 1. 场景定位

### 1.1 主题

唐朝遗迹是一座**地下封印殿**——不是纯粹的建筑，而是一千年前用于镇压初代祖巫的仪祭空间，如今因时间侵蚀和封印松动而半塌半存。

### 1.2 核心视觉关键词

| 关键词 | 具体表现 |
|--------|---------|
| 斗拱 | 宫柱顶部横梁装饰 |
| 柱廊 | 成排宫柱 + 檐口 |
| 台阶 | 不同高度的地坪，营造纵深 |
| 宫墙 | 唐风砖外墙，局部碎裂露出内部 |
| 残破屋檐 | 顶部区块残留的瓦片檐口 |
| 封印台 | 中央凸起的仪式平台，封印核心居中 |
| 壁画 | 墙面残缺壁画（侧室） |
| 烛台 | 唐风灯替换为更贴合的烛台造型 |
| 破损帷幔 | 主殿墙壁残留的布幔装饰 |
| 杂草藤蔓 | 枯藤从裂缝蔓延，杂草在角落生长 |

### 1.3 颜色系统

| 颜色 | 色值 (RGB) | 用途 |
|------|-----------|------|
| 暗红 | (140, 45, 35) | 宫砖主色、柱底 |
| 旧金 | (180, 145, 55) | 金纹砖线、封印符文、灯 |
| 灰褐 | (85, 65, 45) | 普通砖墙、地面 |
| 墨绿 | (35, 75, 30) | 藤蔓、苔痕 |
| 深灰 | (55, 50, 50) | 裂砖、碎石 |
| 赭石 | (160, 100, 40) | 柱身、台阶侧边 |
| 朱砂 | (195, 60, 40) | 封印核心、符文发光 |
| 石青 | (45, 85, 110) | 壁画底色 |

> **原则**：不用纯棕色——暗红+赭石+旧金+灰褐形成唐风暖色系；墨绿和石青做冷色点缀。

---

## 2. Tileset 规格

### 2.1 方块清单

| 内部 ID | 中文名 | 类型 | 尺寸 | 镐力 | 说明 |
|---------|--------|------|------|------|------|
| `TangBrick` | 唐风砖 | 固体方块 | 1×1 | 35% | **已有**，主结构方块 |
| `CrackedTangBrick` | 裂纹唐宫砖 | 固体方块 | 1×1 | 35% | 外墙碎裂变体，随机替换 |
| `GoldVeinBrick` | 金纹地砖 | 固体方块 | 1×1 | 50% | 主殿地板，带金色纹路 |
| `TangPillar` | 唐风柱 | 固体方块 | 1×1 | 50% | 装饰柱身，已有 ID 注册 |
| `BrokenPillar` | 断柱 | 固体方块 | 1×1 | 35% | 半截残柱，倒塌区域用 |
| `TangEaveTile` | 唐风屋檐瓦 | 固体方块 | 1×1 | 50% | 顶部檐口装饰 |
| `TangStepTile` | 唐风台阶 | 固体方块 | 1×1 | 35% | 台阶过渡方块 |
| `TangSealCore` | 封印核心 | 多方块 | 2×2 | 50% | **已有**，Boss 召唤触发器 |
| `SealRuneTile` | 封印符文砖 | 固体方块 | 1×1 | 50% | 主殿地板符文图案，已有 ID 注册 |

### 2.2 墙壁清单

| 内部 ID | 中文名 | 类型 | 说明 |
|---------|--------|------|------|
| `TangBrickWall` | 唐宫墙 | 背景墙 | **新增**，主结构背景墙 |
| `MuralWall` | 残破壁画墙 | 背景墙 | 侧室专用，带残缺壁画图案 |
| `SealRuneWall` | 封印纹墙 | 背景墙 | 主殿封印核心后方墙壁 |
| `CrackedStoneWall` | 裂石墙 | 背景墙 | 倒塌区域、破洞处的碎石墙 |

### 2.3 家具/装饰清单

| 内部 ID | 中文名 | 类型 | 说明 |
|---------|--------|------|------|
| `TangLantern` | 唐风灯 | 家具（光源） | **已有 ID 注册**，替换当前火炬占位 |
| `TangCenser` | 香炉 | 家具 | 主殿四角冒烟装饰 |
| `BrokenScreen` | 破屏风 | 家具 | 前厅入口/侧室装饰 |
| `ScrollRack` | 卷轴架 | 家具 | 侧室，可右键交互读卷轴 |
| `MuralDeco` | 残壁画 | 家具 | 墙壁附着装饰 |
| `DeadVine` | 枯藤 | 家具 | 从天花板/裂缝垂下 |
| `WeedTuft` | 杂草丛 | 家具 | 角落地面装饰 |
| `RubblePile` | 碎石堆 | 家具 | 倒塌区域散落 |
| `BrokenBeam` | 破木梁 | 家具 | 天花板塌陷后残留 |

### 2.4 实现优先级

**P0（本迭代必做）**：
- `CrackedTangBrick`、`GoldVeinBrick`、`TangPillar`
- `TangBrickWall`、`MuralWall`（单帧）、`SealRuneWall`（单帧）
- `TangLantern`、`DeadVine`、`WeedTuft`、`RubblePile`
- `TangSealCore` 视觉效果强化

**P1（本迭代如时间允许）**：
- `BrokenPillar`、`TangEaveTile`、`TangStepTile`
- `CrackedStoneWall`
- `TangCenser`、`BrokenScreen`

**P2（后续迭代）**：
- `ScrollRack`、`MuralDeco`、`BrokenBeam`
- `MuralWall` 残破动画帧

---

## 3. 模块化结构设计

### 3.0 结构生成管线约定

唐朝遗迹的主体宫殿不再继续依赖纯手写随机生成来表达建筑轮廓。

采用 **StructureHelper 模板 + WorldGen 后处理** 的两段式管线：

1. **StructureHelper 模板**
   - 负责中式宫殿的第一眼轮廓：重檐屋顶、飞檐、斗拱带、柱网、台基、主殿中轴。
   - 模板文件放在 `Structures/TangRelic/`。
   - 当前预留模板：
     - `Structures/TangRelic/TangPalace_Main_A.shstruct`
     - `Structures/TangRelic/TangPalace_Main_B_CollapsedRoof.shstruct`
     - `Structures/TangRelic/TangPalace_Main_C_BuriedLeft.shstruct`
   - 模板目标尺寸为 `64×40`，封印核心偏移为 `(+36, +26)`。

2. **WorldGen 后处理**
   - 负责地下洞室、地形包裹、塌陷破洞、碎石、藤蔓、杂草、矿石侧室和最终 frame 修正。
   - 封印核心仍由代码放置，不直接写进模板，避免 Boss 召唤逻辑散落在结构文件中。
   - 如果 StructureHelper 未加载或模板不存在，生成器必须回退到当前程序化遗迹，保证模组可独立编译和测试。

> 一阶段已经打通工具链、目录契约和软依赖放置桥接；二阶段重点是进游戏搭建并导出真实 `.shstruct` 模板。

### 3.1 整体布局（俯视图）

```
                          ← 约 48 格 →
    ┌────────────────────────────────────────────────┐  ↑
    │ TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT │  │
    │ T~~  ~~  ~~  ~~  ~~  ~~  ~~  ~~  ~~  ~~  ~~T │  │  倒塌屋檐区
    │ T~~  .   .   .   .   .   .   .   .   .   .T │  │
    │ T╔══╗ . [侧室A] .  .   ╔════╗ . [侧室B] .T │  │
    │ T║PI║ .  壁画  . .   ║ 主殿 ║ .  卷轴  .T │  │
    │ T║柱║ .  陶罐  . .   ║      ║ .  矿石  .T │  │
 约 │ T╚══╝ .  .  .  . .   ║ 封   ║ .  .  .  .T │  │
 55 │ T====台阶下降====╗  .   ║ 印   ║ . =台阶= T │  │
 格 │ T  [前厅/入口]   ║  .   ║ 台   ║ .  .  .  T │  │
    │ T  陶罐+金币+碑文 ║══.══╣  S   ╠══.══╗ T │  │
    │ T  .  .  .  .  . ║  .   ║ 核心 ║ .   ║ T │  │
    │ T====台阶上升====╝  .   ║      ║ .   ║ T │  │
    │ T~~  .   .   .   .  .   ╚════╝ . 侧室C T │  │  塌陷暗室
    │ T~~  ~~  ~~  ~~  ~~  ~~  ~~  ~~  ~~  ~~  ~~T │  │
    │ TTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTTT │  │
    └────────────────────────────────────────────────┘  ↓

    E = 入口塌陷通道（左）
    S = 封印核心（中心偏右）
    PI = 宫柱
    T = 唐宫砖外墙
    ~ = 破碎/塌陷区域
```

### 3.2 Prefab 函数集

每个 prefab 是一个独立静态方法，接受 origin (x, y) 作为基准坐标。

| 函数名 | 职责 | 尺寸 |
|--------|------|------|
| `BuildCollapsedEntrance(x, y)` | 入口塌陷通道——不规则碎石边框 + 枯藤 | 宽 3×长 12-25 |
| `BuildFrontHall(x, y)` | 前厅——台阶、陶罐、金币、碑文 | ~12×8 |
| `BuildMainHall(x, y)` | 主殿——封印台、符文地板、四角柱、宫灯 | ~20×16 |
| `BuildSideChamberA(x, y)` | 侧室 A——壁画墙、陶罐 | ~8×6 |
| `BuildSideChamberB(x, y)` | 侧室 B——散落矿石、卷轴架 | ~8×6 |
| `BuildHiddenCell(x, y)` | 侧室 C（暗室）——塌陷破洞、碎石堆 | ~6×5 |
| `BuildSealSanctum(x, y)` | 封印台——凸起平台 + 封印核心 + 符文地板 + 封印纹墙 | 包含在主殿内 |
| `ScatterRubbleAndVines(x, y, w, h)` | 在指定区域散落碎石堆和枯藤 | 区域参数 |
| `PaintMurals(x, y, wallType)` | 在指定墙面放置壁画墙 | 位置参数 |

### 3.3 各区域详细规格

#### 3.3.1 入口塌陷通道

- 宽度 3 格，长度 12-25 格（随机）
- 地板/天花板由 `CrackedTangBrick`（60%）+ `TangBrick`（40%）组成
- 通道两端各散落 2-4 个 `RubblePile`
- 天花板随机垂下 3-6 条 `DeadVine`
- 背景墙用 `CrackedStoneWall`
- 通道右侧连接前厅入口（门洞已在 BuildFrontHall 中处理）

#### 3.3.2 前厅

- 约 12×8 内部空间
- 入口处台阶：2 级 `TangStepTile` 下降（向主殿方向）
- 中央放置碑文（Sign tile，文字："封印已松动。破之者，承其重。"）
- 散落 3-5 个陶罐
- 地面散落 3-6 堆金币（银币 × 5-20）
- 背景墙：`TangBrickWall` + 随机 1-2 块 `MuralWall`
- 角落散落 `RubblePile` 和 `WeedTuft`

#### 3.3.3 主殿

- 约 20×16 内部空间，是遗迹最大的房间
- **封印台**：中央 6×5 凸起平台（1 格高），由 `GoldVeinBrick` 构成
  - 台面上以 `SealRuneTile`（4 块）围绕封印核心形成十字/菱形图案
  - 2×2 的 `TangSealCore` 居中
  - 封印核心后方墙壁为 `SealRuneWall`（视觉焦点）
- **四角柱**：4 根 `TangPillar`，每根高 6 格，顶部带 `TangEaveTile` 横檐
- **灯具**：4 角各 1 盏 `TangLantern`
- **地面**：`GoldVeinBrick`（70%）+ `TangBrick`（30%）
- **台阶**：主殿入口处 3 级 `TangStepTile`
- 四角散落 `RubblePile` + `DeadVine`

#### 3.3.4 侧室 A（左上）

- 约 8×6 内部空间
- 背景墙为 `MuralWall`（3-5 块）
- 1-2 个陶罐
- 角落 `WeedTuft`

#### 3.3.5 侧室 B（右上）

- 约 8×6 内部空间
- 地面散落 5-15 块金矿/铂金矿
- `ScrollRack` 家具（P2）
- 背景墙为 `TangBrickWall`

#### 3.3.6 侧室 C（右下暗室）

- 约 6×5 内部空间
- 通过破裂的墙壁（`CrackedTangBrick` + 破洞）与主殿相连
- 背景墙为 `CrackedStoneWall`
- 散落大量 `RubblePile`（3-6 个）
- `DeadVine` 从天花板垂下
- 暗示上方坍塌的通道

### 3.4 方块分布规则

| 方块类型 | 外墙 | 内墙 | 地板 | 天花板 |
|---------|------|------|------|--------|
| `TangBrick` | 70% | 80% | 30% | 70% |
| `CrackedTangBrick` | 30% | 20% | 0% | 30% |
| `GoldVeinBrick` | 0% | 0% | 70% (主殿) | 0% |
| `TangPillar` | 0% | 柱专用 | 0% | 0% |

> 内墙裂纹少于外墙，营造"外墙风化、内里相对完整"的历史层次感。

---

## 4. 交互内容

### 4.1 封印核心视觉强化

| 项目 | 当前状态 | v2 目标 |
|------|---------|--------|
| 贴图 | 占位 32×32 金色方块 | 自定义 32×32：金色封印符文字符在深色石台上，带呼吸式发光（帧动画） |
| 粒子 | 无 | 破坏前持续散发金色粒子（DustID.GoldCoin，间隔 0.5 秒） |
| 光照 | 无发光 | 微弱金色光照（`Main.tileLighted` 或邻近光源方块） |
| 地图显示 | 有 MapEntry | 保持，颜色改为朱砂色 (195, 60, 40) |
| 破坏反馈 | 只有文字消息 | 文字消息 + 屏幕震动（`ModContent.GetInstance<...>()` 调用震屏） + 金色冲击波粒子爆发 |

### 4.2 侧室叙事

| 位置 | 叙事元素 | 实现方式 |
|------|---------|---------|
| 前厅入口 | 碑文 | Sign tile，文字可右键阅读 |
| 侧室 A | 残破壁画 | MuralWall 背景墙 + 鼠标悬停时显示壁画名称 |
| 侧室 B | 散落矿石 | 暗示遗迹是资源入口 |
| 侧室 C（暗室） | 塌陷碎石 | 暗示上方曾有通道，现已封死 |

### 4.3 探索奖励

| 位置 | 奖励 | 说明 |
|------|------|------|
| 前厅 | 银币 3-6 堆 × 5-20 | 已有 |
| 前厅 | 陶罐随机掉落 | 已有 |
| 侧室 A | 陶罐 × 1-2 | 已有 |
| 侧室 B | 金矿/铂金矿 5-15 块 | 已有 |
| 主殿 | 封印核心（Boss 召唤） | 已有 |
| 侧室 C | 无直接奖励 | 纯粹环境叙事 |

---

## 5. Boss 和材料贴图升级

### 5.1 PrologueBoss Spritesheet

当前使用 48×64 占位贴图。需替换为：

| 项目 | 规范 |
|------|------|
| 帧数 | `Main.npcFrameCount = 4`（空闲 1 帧 → 移动 2 帧 → 攻击 1 帧） |
| 尺寸 | 48×64（3×4 格），可扩展至 56×72 预留特效空间 |
| 设计 | 古代构造体——石/金属混合身躯，眼部/核心发朱砂色光，身体带碎裂纹理 |
| 帧分配 | 帧0: 待机(微浮动)、帧1-2: 移动(交替)、帧3: 攻击(核心变亮, 身体裂纹发光) |
| 受击反馈 | 闪白（tModLoader 默认）足够；额外在 `HitEffect` 中生成碎石粒子 |

### 5.2 物品贴图

| 物品 | 当前 | v2 目标 |
|------|------|--------|
| `SealFragment` | 16×16 金色方块 | 16×16 金色符文碎片，不规则形状 |
| `RelicPrologueMask` | 16×16 紫色方块 | 20×20 古代守卫面具（石质 + 金色纹路） |
| `TangBrickItem` | 复用 TangBrick 方块贴图 | 可接受（方块贴图 = 物品贴图） |

### 5.3 贴图实现顺序

1. 先确保所有 tileset 方块/墙壁有 16×16 占位贴图（当前已有生成脚本）
2. PrologueBoss spritesheet（4 帧 × 48×64 或更大）
3. SealFragment（16×16 不规则金色碎片）
4. RelicPrologueMask（20×20 古代面具）

---

## 6. 代码结构调整

### 6.1 新文件清单

```
Content/Tiles/
  CrackedTangBrick.cs       # 新增
  GoldVeinBrick.cs          # 新增
  TangPillar.cs             # 已有 ID，代码新增
  TangEaveTile.cs           # 新增（P1）
  TangStepTile.cs           # 新增（P1）
  SealRuneTile.cs           # 已有 ID，代码新增
  TangSealCore.cs           # 已有，修改视觉强化

Content/Tiles/Walls/
  TangBrickWall.cs          # 新增
  MuralWall.cs              # 新增
  SealRuneWall.cs           # 新增
  CrackedStoneWall.cs       # 新增（P1）

Content/Tiles/Furniture/
  TangLantern.cs            # 已有 ID，代码新增
  TangCenser.cs             # 新增（P1）
  BrokenScreen.cs           # 新增（P1）
  DeadVine.cs               # 新增
  WeedTuft.cs               # 新增
  RubblePile.cs             # 新增

Content/Worldgen/
  TangRelicGenerator.cs     # 重写为模块化 prefab
```

### 6.2 需要修改的现有文件

| 文件 | 修改内容 |
|------|---------|
| `TangSealCore.cs` | 增加粒子效果、地图颜色改为朱砂色 |
| `TangRelicGenerator.cs` | 完全重写为模块化 prefab 结构 |
| `TangRelicWorld.cs` | validate 调用更新新的方块类型统计 |
| `PrologueBoss.cs` | `Main.npcFrameCount = 4`（当前为 1） |
| `Localization/zh-Hans_Mods.ZuwuLegacy.hjson` | 补全中文本地化 |
| `design/reference/id-registry.md` | 新增方块/墙壁/家具 ID 记录 |

### 6.3 不需要修改的文件

| 文件 | 原因 |
|------|------|
| `TangBrick.cs` | 保持现有实现 |
| `TangBrickItem.cs` | 无需改动 |
| `SealFragment.cs` | 只改贴图，代码不变 |
| `RelicPrologueMask.cs` | 只改贴图，代码不变 |
| `SealShardProjectile.cs` | 无需改动 |
| `TangRelicCommand.cs` | 无需改动 |

---

## 7. 自动验证规范

### 7.1 验证标准

生成后自动检查以下指标。全部通过则日志输出 `Tang Relic validation: PASS`。

| 检查项 | 最低阈值 | 说明 |
|--------|---------|------|
| 封印核心存在 | ≥ 4 tiles | 2×2 = 4 个 tile 均为 TangSealCore |
| 唐宫砖总数 | ≥ 300 | 含 TangBrick + CrackedTangBrick + GoldVeinBrick |
| 裂纹砖数量 | ≥ 30 | CrackedTangBrick 至少占 10% |
| 金纹砖数量 | ≥ 20 | GoldVeinBrick 分布在主殿地板 |
| 宫柱数量 | ≥ 4 | TangPillar 在主殿四角 |
| 背景墙数量 | ≥ 300 | 含 TangBrickWall + MuralWall + SealRuneWall |
| 家具数量 | ≥ 8 | TangLantern(4) + DeadVine(≥2) + RubblePile(≥2) |
| 封印符文存在 | ≥ 4 | SealRuneTile 围绕封印核心 |
| 陶罐数量 | ≥ 4 | 散落在前厅和侧室 |

### 7.2 验证代码位置

`TangRelicGenerator.ValidateRelic()` 方法中更新为以上检查项。

---

## 8. 实现顺序

| 步骤 | 内容 | 预计文件数 | 依赖 |
|------|------|-----------|------|
| 8.1 | tileset 方块（CrackedTangBrick, GoldVeinBrick, TangPillar, SealRuneTile） | 4 cs + 4 png | 无 |
| 8.2 | tileset 墙壁（TangBrickWall, MuralWall, SealRuneWall） | 3 cs + 3 png | 无 |
| 8.3 | tileset 家具（TangLantern, DeadVine, WeedTuft, RubblePile） | 4 cs + 4 png | 无 |
| 8.4 | 中文本地化补全 | 1 hjson | 8.1-8.3 |
| 8.5 | TangSealCore 视觉强化（粒子+地图色） | 1 cs 修改 | 无 |
| 8.6 | 模块化 prefab 生成器重写 | 1 cs 重写 | 8.1-8.3 |
| 8.7 | 自动验证更新 | 1 cs 修改 | 8.6 |
| 8.8 | PrologueBoss spritesheet 更新 | 1 png + 1 cs 修改 | 无 |
| 8.9 | 物品贴图更新 | 2 png | 无 |

> 各步骤相对独立，可并行推进 8.1-8.5；8.6 依赖前三步完成。

---

*本文档在实现过程中如有调整，需同步更新，保持设计/实现一致。*

