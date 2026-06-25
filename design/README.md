# 设计文档索引

本文档是 `design/` 目录的入口和落位指南。
新增设计文档前先确认它属于哪个目录；如果一个文档同时影响多个系统，应优先放在主职责目录，并在相关文档中引用它。

## 1. 目录结构

```text
design/
  README.md
  content/
    bosses/
      boss-stats.md
      fights/
        01-prologue-boss.md
        02-rushou.md
        03-goumang.md
        04-shoujiang.md
    events/
      overview.md
    items/
      overview.md
      drop-tables.md
    npcs/
      town-npcs.md
      hostile.md
    worldgen/
      overview.md
      structures/
      biomes/
      ores/
    cosmetics/
  systems/
    overview.md
  progression/
    lore.md
    boss-order.md
  reference/
    id-registry.md
    art-pipeline.md
  engineering/
    dev-notes.md
  tasks/
    todo.md
```

## 2. 文档落位规则

| 目录 | 放置内容 | 示例 |
|------|----------|------|
| `design/content/bosses/` | Boss 总体数值、阶段定位、战斗专题 | `boss-stats.md`、`fights/01~04-*.md` |
| `design/content/events/` | 入侵事件、波次、小 Boss、事件奖励、三级升级机制 | `overview.md` |
| `design/content/items/` | 物品、装备、材料、掉落、配方 | `overview.md`、`drop-tables.md` |
| `design/content/npcs/` | 敌怪、友好 NPC、生成条件、对话方向 | `hostile.md`、`town-npcs.md` |
| `design/content/worldgen/` | 世界生成总规则、结构、群系、矿石 | `overview.md` |
| `design/content/worldgen/structures/` | 单个结构或遗迹专题 | `tang-relic-v2.md` |
| `design/content/worldgen/biomes/` | 新群系专题 | `plague-marsh.md` |
| `design/content/worldgen/ores/` | 矿石生成专题和参数表 | `xuanjin-ore.md` |
| `design/content/cosmetics/` | 宠物、坐骑、时装、装饰收藏品 | `pets-mounts.md` |
| `design/systems/` | 强化、法宝、技能、配置、多人同步等跨内容系统 | `overview.md`、`multiplayer.md` |
| `design/progression/` | Boss 顺序、阶段映射、剧情叙事、版本切片 | `lore.md`、`boss-order.md` |
| `design/reference/` | ID 注册、术语表、命名表、美术规范等权威参考 | `id-registry.md`、`art-pipeline.md` |
| `design/engineering/` | 构建、测试、自动验证、路径问题、开发记录 | `dev-notes.md` |
| `design/tasks/` | 待办、检查清单、短期执行记录 | `todo.md` |

## 3. 根目录文档职责

- `agents.md`：项目总纲、原则、协作和工程约定；不写具体 Boss 排期。
- `roadmap.md`：总体剧情、阶段路线和全模组进度规划；不写代码实现细节。
- `design/README.md`：设计文档索引和落位规则。

## 4. 引用维护规则

- 移动或重命名文档时，必须在同一次改动中更新所有引用。
- 文档引用使用从仓库根目录开始的路径，例如 `design/content/items/drop-tables.md`。
- 不使用裸文件名引用专题文档，除非该文件在同一目录下。
- 新增内部 ID 前先更新 `design/reference/id-registry.md`。
- 新增贴图、美术规格或资源命名规则时，先更新 `design/reference/art-pipeline.md`。
