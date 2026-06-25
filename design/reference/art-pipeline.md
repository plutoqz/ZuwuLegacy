# 贴图美术流程

本文档定义本模组贴图、美术资源和像素资产的制作流程。
目标是让 Boss、材料、方块、家具、UI 图标在风格上统一，并且能稳定进入 tModLoader 项目。

## 1. 核心原则

- 不把 AI 高分辨率图直接当最终游戏贴图；它可以用于概念稿、姿态参考和配色探索。
- 最终入库的游戏贴图必须经过像素化清理，边缘、轮廓、透明区和帧尺寸要可控。
- 先保证游戏内可读性，再追求细节。Terraria 战斗中玩家首先看轮廓、颜色和动作节奏。
- Boss、方块、家具、材料图标分别建立规格，不用同一套尺寸和细节标准硬套。

## 2. 资产阶段

| 阶段 | 用途 | 可以进入游戏 | 要求 |
|------|------|--------------|------|
| `placeholder` | 编码和功能验证 | 可以 | 轮廓清楚、尺寸正确、不会透明缺失 |
| `playtest` | 早期试玩和机制验证 | 可以 | 配色基本统一，有基础阴影和关键帧 |
| `final` | 正式发布 | 可以 | 风格统一、动画完整、像素边缘干净 |
| `concept` | 视觉探索 | 不直接进入游戏 | 可由 AI、草图、参考拼贴生成 |

早期开发允许使用 `placeholder`，但每个占位资源都必须在任务清单中登记，避免长期遗留。

## 3. 推荐目录

```text
Assets/
  Source/
    Concepts/      # AI 概念图、参考拼贴、草图，不被游戏加载
    Aseprite/      # Aseprite / PSD 等源文件
    References/    # 风格参考、实物参考、公开资料链接整理

Content/
  NPCs/            # Boss / NPC 最终 PNG，文件名与类名一致
  Items/           # 物品图标最终 PNG
  Projectiles/     # 弹幕最终 PNG
  Tiles/           # 方块最终 PNG
  Tiles/Furniture/ # 家具最终 PNG
  Tiles/Walls/     # 墙最终 PNG
```

`Assets/Source/` 保存不可直接加载的源文件和概念文件；`Content/` 下只放 tModLoader 会加载的最终 PNG。

## 4. 规格模板

新增重要资产前，先在对应设计文档中写出下列规格。

| 字段 | 说明 |
|------|------|
| 资产名 | 中文名 + 内部 ID |
| 类型 | Boss / 物品 / 方块 / 家具 / 弹幕 / UI |
| 游戏尺寸 | 例如 16×16、32×32、96×96、192×128 |
| 帧数 | 静态为 1；动画写清横向/纵向帧排列 |
| 主色 | 2~4 个主色，避免每个资产各自乱飞 |
| 轮廓要求 | 远距离能否一眼看出身份 |
| 动作需求 | Boss 待机、攻击、受击、死亡；家具是否发光 |
| 实现路径 | 最终 PNG 放在哪个 `Content/` 目录 |
| 当前阶段 | `placeholder` / `playtest` / `final` |

## 5. Boss 贴图流程

1. 先做剪影：确定体型、朝向、弱点位置和碰撞盒。
2. 再做静态彩色稿：确认主题、主色、盔甲/肢体/武器等关键视觉符号。
3. 游戏内验证静态图：检查尺寸、出生位置、碰撞盒、血条位置和弹幕遮挡。
4. 再补动画帧：优先补待机、移动、主要攻击，不先做复杂演出。
5. 最后补特效：发光、残影、粒子和屏幕效果必须服务于招式可读性。

第一个祖巫类 Boss 不建议一开始追求完整大动画；先做到静态图 + 2~4 帧核心动作，更利于快速验证战斗体验。

## 6. 物品与材料图标流程

- 常规材料优先使用 16×16 或 20×20。
- 武器和法宝图标可使用 32×32 或更大，但必须与 Terraria 物品栏读图习惯一致。
- 材料图标要避免只靠颜色区分，最好有形状差异：碎片、核心、矿块、羽毛、鳞片、印章各自轮廓不同。
- 同系列材料共享配色和光源方向，差异来自形状与符号。

## 7. 方块、墙和家具流程

- 方块先做 16×16 基础块，再做连接边、裂纹、苔痕等变体。
- 墙面图优先保证大面积铺设时不产生明显重复噪点。
- 家具先围绕结构主题做一套小件：灯、柱、残瓦、壁画、藤蔓、杂草、碎石。
- 唐朝遗迹的美术优先级高于后续区域，因为它是玩家第一次看到模组风格的入口。

## 8. AI 辅助使用规则

AI 图像生成适合做：
- Boss 概念方向
- 宫殿残片、壁画、纹样参考
- 配色草案
- 物品图标轮廓探索

AI 图像生成不适合直接做：
- 最终像素帧
- 可无缝平铺的方块
- 精确动画序列
- 需要透明边缘干净的图标

推荐流程是：AI 概念图 -> 人工挑选剪影与配色 -> 像素工具重绘 -> 游戏内验证 -> 迭代。

### 8.1 LLM 像素 Harness

小尺寸资产优先使用 LLM 像素 harness，而不是本地 Stable Diffusion。
模型负责输出严格 JSON 像素矩阵，本地脚本负责校验、渲染和生成 contact sheet。
默认输出目录为 `Assets/Source/Concepts/llm-pixels/`，不得直接覆盖 `Content/` 下的正式 PNG。

生成提示：

```powershell
node tools/artgen/make_llm_prompt.js `
  --manifest tools/artgen/manifests/tang_relic_llm_pixels.json `
  --variants 4 `
  --out Assets/Source/Concepts/llm-pixels/prompts/tang-relic-all.json
```

校验与渲染：

```powershell
node tools/artgen/validate_pixel_json.js `
  --input Assets/Source/Concepts/llm-pixels/raw/tang-relic-output.json

node tools/artgen/render_pixel_json.js `
  --input Assets/Source/Concepts/llm-pixels/raw/tang-relic-output.json `
  --run-id tang-relic-001
```

每次生成必须保留 `report.md` 和 `contact_sheet.html`，由人工筛选候选后再进入像素清理和正式入库。
Boss 静态图和动画暂不使用逐像素矩阵工作流，避免 token 成本和一致性问题。

## 9. 当前美术优先级

| 优先级 | 资产 | 目标阶段 |
|--------|------|----------|
| P0 | 唐朝遗迹方块、墙、柱、灯、封印核心、杂草藤蔓、碎石 | `playtest` |
| P0 | 唐朝遗迹引子 Boss 静态图 | `playtest` |
| P1 | 封印残片、遗迹引子面具、封印弹幕 | `playtest` |
| P1 | 蓐收 Boss 概念与静态图 | `placeholder` -> `playtest` |
| P2 | 玄金/古木材料与装备图标 | `placeholder` -> `playtest` |

## 10. 验收标准

- PNG 透明背景正确，无白边、黑边或误填充。
- 文件名与类名或内部 ID 对齐。
- 游戏内实际尺寸合理，不遮挡 UI，不让碰撞盒明显违和。
- 动画帧尺寸一致，帧数和代码读取方式一致。
- 重要资产在游戏内截图检查，不只看图片编辑器预览。
