# 待落实文档清单

本文档记录 `design/` 下所有待撰写的文档，按优先级排列。

---

## 🔴 高优先级 — 阻塞第一个 Boss 开发

| # | 文档 | 主要内容 | 状态 |
|---|------|---------|------|
| 1 | `design/systems/overview.md` | 强化公式 / 法宝槽位与合成树 / 技能分层解锁规则 | ✅ |
| 2 | `design/content/events/overview.md` | 五个事件的波次构成、敌怪类型、持续时间、奖励结算 | ✅ |
| 3 | `../Localization/zh-Hans/` | 所有物品/方块/Boss 的中文 key 注册 | ✅ |
| — | `design/reference/id-registry.md` | 所有内部 ID 集中注册表 | ✅ |

## 🟡 中优先级 — 肉山前开发阶段

| # | 文档 | 主要内容 | 状态 |
|---|------|---------|------|
| 4 | `design/progression/boss-order.md` | 纯速查表，从 roadmap §4 提取 | ✅ |
| 5 | `design/content/bosses/fights/` | 每个 Boss 的技能、阶段切换、弹幕模式等战斗机制 | ✅ 遗迹引子 + 蓐收 + 句芒 + 守将（肉前完成） |
| 6 | `../Content/` 初始化 | 按 agents.md §10.3 建空目录 + 首个 .cs 骨架 | ✅ 肉前代码完成 |
| 7 | `design/content/npcs/hostile.md` | 新敌怪的 AI、属性、生成条件（原 `npcs.md`，更名以区分） | ✅ |
| 8 | `design/content/npcs/town-npcs.md` | 友好城镇 NPC：名称、入住条件、出售物品、对话文本 | ✅ |

## 🟢 低优先级 — 肉后开发前

| # | 文档 | 主要内容 | 状态 |
|---|------|---------|------|
| 9 | `design/content/items/overview.md` §3~§6 补全 | 肉后及终局装备完整数值（当前仅有模板） | ❌ |
| 10 | `design/content/worldgen/biomes/overview.md` | 新群系的完整规格：背景、音乐、敌怪生成表、特有资源、群系宝箱 | ❌ |
| 11 | `design/systems/config.md` | Mod 配置项：难度倍率开关、事件触发方式、掉落倍率等 | ❌ |
| 12 | `design/systems/cross-mod.md` | Boss Checklist 兼容 / 与其他大型模组的进度锚点对照 / 材料互换配方 | ❌ |

## 🔵 设计层待讨论 — 不阻塞开发

| # | 文档 | 主要内容 |
|---|------|---------|
| 13 | `design/progression/lore.md` | 传说文本/碑文/对话库（世界观起源、祖巫牺牲、万象真相、唐朝封印、玩家叙事弧线、叙事载体设计） | ✅ |
| 14 | `design/content/cosmetics/pets-mounts.md` | Boss 宠物掉落、坐骑设计 |
| 15 | `design/systems/multiplayer.md` | 多人平衡：Boss 阶段锁、法宝/技能同步、事件进度共享 |
| 16 | `design/reference/art-pipeline.md` | 贴图规格、资产阶段、AI 概念图使用规则、验收标准 | ✅ |

---

---

*最后更新：2025-07-15*

### 最近完成（2025-07-15）

- ✅ `design/progression/lore.md` — 完整世界观剧情文档（C-A-A-B 叙事组合）
- ✅ `design/systems/overview.md` §5 — 封印师职业系统（灵力/符箓/阵法书/封印伤害类型）
- ✅ `design/content/items/overview.md` §2 — 肉前 L1/L2 扩展至五职业（6 武器 + 5 头盔）
- ✅ `design/content/items/overview.md` §3 — 肉后装备模板扩展至五职业（每层 6 武器 + 5 头盔）
- ✅ `design/reference/id-registry.md` — 注册 12 个新武器/头盔 ID + 伤害类型 + 召唤物弹幕 ID
- ✅ `design/content/events/overview.md` — 5 个事件完整设计 + 三级升级机制 + 30+ 敌怪 ID 注册
- ✅ `design/content/bosses/fights/02~04` — 蓐收/句芒/守将三个肉前 Boss 完整战斗设计
- ✅ `Content/` 肉前代码 — 蓐收/句芒/守将 3 Boss + L1/L2 全装备 + 4 NPC + 矿石世界生成（共 75+ .cs 文件）
- ✅ `design/systems/overview.md` — 强化→八卦炉 + 法宝四件套配方+强良翕兹拆分+炼器师进阶 + 技能→传功长老消耗祖巫之核
- ✅ `design/reference/id-registry.md` — §12~§14：城镇 NPC 6 项 + 技能消耗品 3 项 + 八卦炉方块 ID

