# 内部 ID 注册表

本文档是所有物品、方块、Boss 内部 ID 的**单一事实源**。
其他 `design/` 文档引用 ID 时均以此表为准。
新增内容时，先在此表注册 ID，再写入对应设计文档。

---

## 1. Boss NPC ID

| 内部 ID | 中文名 | 类型 | 阶段 |
|---------|--------|------|------|
| `PrologueBoss` | 唐朝遗迹引子 | 穿插 | 肉前 |
| `Rushou` | 金之祖巫·蓐收 | 祖巫 | 肉前 |
| `GouMang` | 木之祖巫·句芒 | 祖巫 | 肉前 |
| `ShouJiang` | 唐朝遗迹守将 | 穿插 | 肉前 |
| `TianWu` | 风之祖巫·天吴 | 祖巫 | 肉后 |
| `YiShiOutpost` | 疫尸系前哨 Boss | 穿插 | 肉后 |
| `AltarGuardian` | 祭坛守卫 | 穿插 | 肉后 |
| `QiangLiang` | 雷之祖巫·强良 | 祖巫 | 肉后 |
| `XiZi` | 电之祖巫·翕兹 | 祖巫 | 肉后 |
| `SheBiShi` | 雨疫之祖巫·奢比尸 | 祖巫 | 肉后 |
| `ZhuRong` | 火之祖巫·祝融 | 祖巫 | 肉后 |
| `GongGong` | 水之祖巫·共工 | 祖巫 | 肉后 |
| `JiuTouChong` | 九头虫 | 镇守 | 肉后 |
| `XuanMing` | 冰之祖巫·玄冥 | 祖巫 | 月后 |
| `HouTu` | 土之祖巫·后土 | 祖巫 | 月后 |
| `QingLong` | 四象·青龙 | 镇守 | 封印崩坏后 |
| `BaiHu` | 四象·白虎 | 镇守 | 封印崩坏后 |
| `ZhuQue` | 四象·朱雀 | 镇守 | 封印崩坏后 |
| `XuanWu` | 四象·玄武 | 镇守 | 封印崩坏后 |
| `RiftGuardian` | 裂隙守卫 | 穿插 | 封印崩坏后 |
| `ZhuJiuYin` | 时间之祖巫·烛九阴 | 祖巫 | 封印崩坏后 |
| `DiJiang` | 空间之祖巫·帝江 | 祖巫 | 封印崩坏后 |
| `XingTian` | 刑天 | 镇守 | 封印崩坏后 |
| `WanXiangGuixu` | 万象归墟 | 终局 | 封印崩坏后 |

---

## 2. Boss 掉落材料 ID

| 内部 ID | 中文名 | 来源 Boss | 用途 |
|---------|--------|----------|------|
| `SealFragment` | 封印残片 | 引子 / 守将 / 前哨 | 祭仪材料 |
| `RushouGold` | 蓐收之金 | 蓐收 | 玄金系列装备 |
| `RushouCore` | 蓐收之核 | 蓐收 | 金行之印 |
| `GouMangSprout` | 句芒之芽 | 句芒 | 古木系列装备 |
| `GouMangCore` | 句芒之核 | 句芒 | 木行之印 |
| `ShouJiangSeal` | 守将之印 | 守将 | 肉前最终强化 + 肉山召唤前置 |
| `TianWuWind` | 天吴之风 | 天吴 | 风鸣系列装备 |
| `TianWuCore` | 天吴之核 | 天吴 | 风行之印 |
| `YiShiMarrow` | 疫尸之髓 | 疫尸前哨 | 瘟疫系前哨材料 |
| `AltarKey` | 祭坛之匙 | 祭坛守卫 | 祭坛解锁 |
| `QiangLiangThunder` | 强良之雷 | 强良 | 雷鸣系列装备 |
| `QiangLiangCore` | 强良之核 | 强良 | 雷音之印（与翕兹核合成） |
| `XiZiLightning` | 翕兹之电 | 翕兹 | 电掣系列装备 |
| `XiZiCore` | 翕兹之核 | 翕兹 | 雷音之印（与强良核合成） |
| `SheBiShiPlague` | 奢比尸之疫 | 奢比尸 | 疫腐系列装备 |
| `SheBiShiCore` | 奢比尸之核 | 奢比尸 | 雨疫之印 |
| `ZhuRongFlame` | 祝融之炎 | 祝融 | 熔核系列装备 |
| `ZhuRongCore` | 祝融之核 | 祝融 | 火炎之印 |
| `GongGongWater` | 共工之水 | 共工 | 沧潮系列装备 |
| `GongGongCore` | 共工之核 | 共工 | 水行之印 |
| `NineHeadScale` | 九头之鳞 | 九头虫 | 水系法宝材料 |
| `XuanMingIce` | 玄冥之冰 | 玄冥 | 霜晶系列装备 |
| `XuanMingCore` | 玄冥之核 | 玄冥 | 冰霜之印 |
| `HouTuVein` | 后土之脉 | 后土 | 地脉系列装备 |
| `HouTuCore` | 后土之核 | 后土 | 地脉之印 |
| `SealBreakKeyShard` | 破封之钥碎片 | 后土 | 合成破封之钥 |
| `QingLongScale` | 青龙之鳞 | 青龙 | 四象法宝材料 |
| `BaiHuFang` | 白虎之牙 | 白虎 | 四象法宝材料 |
| `ZhuQueFeather` | 朱雀之羽 | 朱雀 | 四象法宝材料 |
| `XuanWuShell` | 玄武之甲 | 玄武 | 四象法宝材料 |
| `FourSymbolsCore` | 四象之核 | 四象圣兽×4 | 合成四象之印（青龙鳞+白虎牙+朱雀羽+玄武甲） |
| `RiftDust` | 裂隙之尘 | 裂隙守卫 / 裂隙守卫长 | 封印崩坏后祭仪材料 |
| `ZhuJiuYinTime` | 烛九阴之时 | 烛九阴 | 时序系列装备 |
| `ZhuJiuYinCore` | 烛九阴之核 | 烛九阴 | 时序之印 |
| `DiJiangSpace` | 帝江之空 | 帝江 | 空裂系列装备 |
| `DiJiangCore` | 帝江之核 | 帝江 | 空裂之印 |
| `XingTianBlood` | 刑天之血 | 刑天 | 终局镇守材料 |
| `XingTianCore` | 刑天之核 | 刑天 | 归墟之印组件 |
| `GuixuDust` | 归墟之尘 | 万象归墟 / 归墟先驱 | 终局材料 |
| `WanXiangCore` | 万象之核 | 万象归墟 | 归墟之印组件 |

---

## 3. 矿石 ID

| 内部 ID | 中文名 | 阶段 |
|---------|--------|------|
| `XuanJinOre` | 玄金矿 | 肉前 |
| `GuMuCrystal` | 古木晶 | 肉前 |
| `FengMingStone` | 风鸣石 | 肉后 |
| `LeiMingCrystal` | 雷鸣晶 | 肉后 |
| `YiFuOre` | 疫腐矿 | 肉后 |
| `RongHeOre` | 熔核矿 | 肉后 |
| `CangChaoStone` | 沧潮石 | 肉后 |
| `ShuangJingOre` | 霜晶矿 | 月后 |
| `DiMaiCrystal` | 地脉晶 | 月后 |
| `HunDunOre` | 混沌矿 | 封印崩坏后 |
| `ShiXuCrystal` | 时序晶 | 封印崩坏后 |

---

## 4. 合金/进阶材料 ID

| 内部 ID | 中文名 | 来源 |
|---------|--------|------|
| `XuanJinBar` | 玄金锭 | 玄金矿 ×4 熔炼 |
| `GuMuBar` | 古木锭 | 古木晶 ×4 熔炼 |
| `FengMingBar` | 风鸣锭 | 风鸣石 ×4 熔炼 |
| `LeiMingBar` | 雷鸣锭 | 雷鸣晶 ×4 熔炼 |
| `YiFuBar` | 疫腐锭 | 疫腐矿 ×4 熔炼 |
| `RongHeBar` | 熔核锭 | 熔核矿 ×4 熔炼 |
| `CangChaoBar` | 沧潮锭 | 沧潮石 ×4 熔炼 |
| `ShuangJingBar` | 霜晶锭 | 霜晶矿 ×4 熔炼 |
| `DiMaiBar` | 地脉锭 | 地脉晶 ×4 熔炼 |
| `HunDunBar` | 混沌锭 | 混沌矿 ×4 熔炼 |
| `ShiXuBar` | 时序锭 | 时序晶 ×4 熔炼 |
| `ShouJiangAlloy` | 守将合金 | 守将之印 + 玄金锭 + 古木锭 |

---

## 5. 装备 ID（肉前）

| 内部 ID | 中文名 | 类型 |
|---------|--------|------|
| `XuanJinSword` | 玄金剑 | 宽剑（近战） |
| `XuanJinBow` | 玄金弓 | 弓（远程） |
| `XuanJinStaff` | 玄金法杖 | 魔法 |
| `XuanJinSummonStaff` | 玄金召唤杖 | 召唤 |
| `XuanJinWhip` | 玄金鞭 | 召唤（鞭） |
| `XuanJinTalisman` | 玄金符箓 | 封印（符箓） |
| `XuanJinHelmet` | 玄金头盔 | 防具（战士） |
| `XuanJinMask` | 玄金面罩 | 防具（射手） |
| `XuanJinCrown` | 玄金头冠 | 防具（法师） |
| `XuanJinCirclet` | 玄金头环 | 防具（召唤师） |
| `XuanJinHairpin` | 玄金发冠 | 防具（封印师） |
| `XuanJinChestplate` | 玄金胸甲 | 防具（共享） |
| `XuanJinGreaves` | 玄金护胫 | 防具（共享） |
| `GuMuSword` | 古木剑 | 宽剑（近战） |
| `GuMuBow` | 古木弓 | 弓（远程） |
| `GuMuStaff` | 古木法杖 | 魔法 |
| `GuMuSummonStaff` | 古木召唤杖 | 召唤 |
| `GuMuWhip` | 古木鞭 | 召唤（鞭） |
| `GuMuArrayTome` | 古木阵书 | 封印（阵法书） |
| `GuMuHelmet` | 古木头盔 | 防具（战士） |
| `GuMuMask` | 古木面罩 | 防具（射手） |
| `GuMuHeadgear` | 古木头冠 | 防具（法师） |
| `GuMuCirclet` | 古木头环 | 防具（召唤师） |
| `GuMuHairpin` | 古木发冠 | 防具（封印师） |
| `GuMuChestplate` | 古木胸甲 | 防具（共享） |
| `GuMuLeggings` | 古木护腿 | 防具（共享） |
| `ShouJiangBlade` | 守将战刃 | 宽剑（直接掉落） |

---

## 6. 法宝/饰品 ID

| 内部 ID | 中文名 | 类型 |
|---------|--------|------|
| `GoldElementSeal` | 金行之印 | 法宝组件 |
| `WoodElementSeal` | 木行之印 | 法宝组件 |
| `WindElementSeal` | 风行之印 | 法宝组件 |
| `ThunderElementSeal` | 雷音之印 | 法宝组件 |
| `PlagueElementSeal` | 雨疫之印 | 法宝组件 |
| `FireElementSeal` | 火炎之印 | 法宝组件 |
| `WaterElementSeal` | 水行之印 | 法宝组件 |
| `IceElementSeal` | 冰霜之印 | 法宝组件 |
| `EarthElementSeal` | 地脉之印 | 法宝组件 |
| `SixiangElementSeal` | 四象之印 | 法宝组件 |
| `TimeElementSeal` | 时序之印 | 法宝组件 |
| `SpaceElementSeal` | 空裂之印 | 法宝组件 |
| `GuixuElementSeal` | 归墟之印 | 法宝组件 |
| `GoldEdgeAmulet` | 金锋护符 | 法宝（被动） |
| `WoodSpiritOrb` | 木灵珠 | 法宝（主动） |
| `BiBoFang` | 碧波之牙 | 专属武器 |
| `NineHeadAmulet` | 九首之鳞 | 专属饰品 |
| `CangLongHorn` | 苍龙之角 | 专属武器 |
| `HuXiao` | 虎啸 | 专属武器 |
| `LiHuoFeather` | 离火之羽 | 专属饰品 |
| `XuanJiaShell` | 玄甲之壳 | 专属饰品 |
| `XingTianAxe` | 刑天战斧 | 专属武器 |
| `DuanShouProof` | 断首之证 | 专属饰品 |

---

## 7. 强化石 ID

| 内部 ID | 中文名 | 等级 |
|---------|--------|------|
| `BasicEnhanceStone` | 初级强化石 | L0~L3 |
| `MediumEnhanceStone` | 中级强化石 | L4~L9 |
| `AdvancedEnhanceStone` | 高级强化石 | L10~L11 |
| `UltimateEnhanceStone` | 终级强化石 | L12~L13 |

---

## 8. 事件召唤物 ID

| 内部 ID | 中文名 | 对应事件 |
|---------|--------|---------|
| `CorpseTideSummon` | 尸潮召唤符 | 尸潮蔓延 |
| `ElementalStormSummon` | 元素风暴召唤符 | 元素风暴 |
| `SealFissureSummon` | 封印裂隙召唤符 | 封印裂隙 |
| `TimeAbyssSummon` | 时渊回溯召唤符 | 时渊回溯 |
| `GuixuTideSummon` | 归墟魔潮召唤符 | 归墟魔潮 |

---

## 9. 事件材料 ID

| 内部 ID | 中文名 | 来源事件 |
|---------|--------|---------|
| `YiShiMarrow` | 疫尸之髓 | 尸潮蔓延 |
| `RottenCloth` | 腐化之布 | 尸潮蔓延 |
| `PlagueHeart` | 瘟疫之心 | 疫尸将军 / 君王 |
| `VoidPlagueMarrow` | 虚空疫髓 | 尸潮蔓延 Tier 3 |
| `ElementCore` | 元素核心 | 元素风暴 |
| `GoldDust` | 金之尘 | 元素风暴（金主元素） |
| `WoodDust` | 木之尘 | 元素风暴（木主元素） |
| `WaterDust` | 水之尘 | 元素风暴（水主元素） |
| `FireDust` | 火之尘 | 元素风暴（火主元素） |
| `EarthDust` | 土之尘 | 元素风暴（土主元素） |
| `ElementHarmonizer` | 元素调和剂 | 元素领主 Tier 2/3 |
| `RiftDust` | 裂隙之尘 | 封印裂隙 |
| `TimeSand` | 时序之沙 | 时渊回溯 |
| `GuixuDust` | 归墟之尘 | 归墟魔潮 |
| `VoidCore` | 虚空核心 | 归墟先驱（制作虚无斗篷） |

---

## 10. 事件限定装备 ID

| 内部 ID | 中文名 | 类型 | 来源事件 |
|---------|--------|------|---------|
| `YiFuAmulet` | 疫腐护符 | 饰品 | 尸潮蔓延 |
| `ElementHarmonyAmulet` | 元素调和护符 | 饰品 | 元素风暴 |
| `TimePocketWatch` | 时序怀表 | 饰品 | 时渊回溯 |
| `GuixuGrasp` | 归墟之握 | 饰品 | 归墟魔潮 |
| `VoidCloak` | 虚无斗篷 | 饰品 | 归墟魔潮 |

---

## 11. 事件敌怪 NPC ID

| 内部 ID | 中文名 | 所属事件 | 出现 Tier |
|---------|--------|---------|----------|
| `YiShi` | 疫尸 | 尸潮蔓延 | T1/2/3 |
| `YiShiThrower` | 疫尸投手 | 尸潮蔓延 | T1/2/3 |
| `PlagueVine` | 瘟疫藤蔓 | 尸潮蔓延 | T1/2/3 |
| `PlagueCrawler` | 瘟疫爬虫 | 尸潮蔓延 | T1/2/3 |
| `YiShiWarrior` | 疫尸勇士 | 尸潮蔓延 | T2/3 |
| `PlagueMoth` | 瘟疫飞蛾 | 尸潮蔓延 | T2/3 |
| `CorruptVineMother` | 腐化藤母体 | 尸潮蔓延 | T2/3 |
| `VoidYiShi` | 虚空疫尸 | 尸潮蔓延 | T3 |
| `RiftCrawler` | 裂隙爬虫 | 尸潮蔓延 | T3 |
| `YiShiGeneral` | 疫尸将军 | 尸潮蔓延（小 Boss） | T1/2 |
| `YiShiKing` | 疫尸君王 | 尸潮蔓延（小 Boss） | T3 |
| `GoldSpirit` | 金之灵 | 元素风暴 | T1/2/3 |
| `GoldBomber` | 金之投弹手 | 元素风暴 | T1/2/3 |
| `GoldGolem` | 金之巨像 | 元素风暴 | T1/2/3 |
| `GoldLord` | 金锋领主 | 元素风暴（小 Boss） | T1/2/3 |
| — | （木/水/火/土元素敌怪同理，内部 ID 以 `Wood`/`Water`/`Fire`/`Earth` 前缀） | — | — |
| `SealResidue` | 封印残渣 | 封印裂隙 | T1/2 |
| `AncientWraith` | 古代邪灵 | 封印裂隙 | T1/2 |
| `RiftWalker` | 裂隙行者 | 封印裂隙 | T1/2 |
| `VoidRiftWalker` | 虚空裂隙行者 | 封印裂隙 | T2 |
| `ChaosSealed` | 混沌封印物 | 封印裂隙 | T2 |
| `RiftCaptain` | 裂隙守卫长 | 封印裂隙（小 Boss） | T1/2 |
| `TimeShard` | 时间碎片 | 时渊回溯 | T1/2 |
| `TimeGuardian` | 时序守卫 | 时渊回溯 | T1/2 |
| `TimeEcho` | 时之残像 | 时渊回溯（小 Boss） | T1/2 |
| `VoidShard` | 虚空碎片 | 归墟魔潮 | T1/2 |
| `VoidWalker` | 虚空行者 | 归墟魔潮 | T1/2 |
| `VoidWatcher` | 虚空凝望者 | 归墟魔潮 | T1/2 |
| `VoidBehemoth` | 虚空巨兽 | 归墟魔潮 | T1/2 |
| `VoidSummoner` | 虚空召唤者 | 归墟魔潮 | T1/2 |
| `GuixuHarbinger` | 归墟先驱 | 归墟魔潮（小 Boss） | T1/2 |

> 元素风暴的四系元素敌怪（木/水/火/土）ID 以相同模式替换前缀（`WoodSpirit`/`WaterSpirit` 等），完整列表在敌怪专题文档中展开。

---

## 12. 城镇 NPC ID

| 内部 ID | 中文名 | 职责 | 入住时机 |
|---------|--------|------|---------|
| `RelicSpirit` | 唐朝术士残魂 | 引导 + 剧情递进 | 肉前·序幕 |
| `WanderingMerchant` | 游方商人 | 材料流通 | 肉前·早期 |
| `WeaponSmith` | 铸兵师 | 售卖强化石 | 肉前·早期 |
| `SkillMaster` | 传功长老 | 技能学习 | 肉前·早期 |
| `Artificer` | 炼器师 | 法宝进阶/重铸/材料 | 肉后·中期 |
| `AntiqueCollector` | 古董藏家 | 收集装饰 | 肉后·前期 |

---

## 13. 技能消耗品 ID

| 内部 ID | 中文名 | 用途 | 来源 |
|---------|--------|------|------|
| `OblivionDust` | 忘却之尘 | 遗忘一个已学技能，返还 50% 材料 | 传功长老 |
| `SkillResetTalisman` | 技能冷却重置符 | 重置所有技能冷却（10 分钟冷却） | 传功长老 |
| `TreasureResonanceScroll` | 法宝共鸣卷轴 | 激活当前法宝共鸣技能 | 炼器师（封印崩坏后） |

---

## 14. 方块 ID

| 内部 ID | 中文名 | 用途 |
|---------|--------|------|
| `TangBrick` | 唐风砖 | 遗迹墙壁/地板 |
| `TangBrickWall` | 唐风砖墙 | 遗迹背景墙 |
| `TangPillar` | 唐风柱 | 装饰柱 |
| `TangLantern` | 唐风灯 | 光源 |
| `TangSealCore` | 封印核心 | Boss 召唤触发器 |
| `BaguaFurnace` | 八卦炉 | 终局制作站 + 强化交互（封印崩坏后解锁） |
| `SealRune` | 封印符文 | 装饰性地板图案 |
| `AncientCrackedBrick` | 古裂砖 | 封印崩坏后变异遗迹方块 |

---

## 15. 时装/装饰 ID

| 内部 ID | 中文名 | 来源 |
|---------|--------|------|
| `RelicPrologueMask` | 遗迹引子面具 | 引子 |
| `RushouMask` | 蓐收面具 | 蓐收 |
| `RushouTrophy` | 蓐收 trophy | 蓐收 |
| `GouMangMask` | 句芒面具 | 句芒 |
| `GouMangTrophy` | 句芒 trophy | 句芒 |
| `ShouJiangMask` | 守将面具 | 守将 |
| `ShouJiangTrophy` | 守将 trophy | 守将 |
| `WanXiangMask` | 万象归墟面具 | 万象归墟 |
| `WanXiangTrophy` | 万象归墟 trophy | 万象归墟 |

> 肉后及以上 Boss 的面具/trophy ID 在对应 Boss 开发前注册。

---

## 16. 伤害类型 ID

| 内部 ID | 中文名 | 说明 |
|---------|--------|------|
| `SealDamageClass` | 封印伤害 | 封印师职业专属伤害类型，不受近战/远程/魔法/召唤伤害加成影响 |
| `SpiritPower` | 灵力 | 封印师职业资源，上限 100（随进度增长至 300） |

---

## 17. 召唤物弹幕 ID

| 内部 ID | 中文名 | 来源 | 说明 |
|---------|--------|------|------|
| `XuanJinSpirit` | 玄金灵 | 玄金召唤杖 | 浮游金球，远程发射火花 |
| `GuMuVineSpirit` | 古木藤灵 | 古木召唤杖 | 近身触手，快速鞭打 |
| `SealSuppressionArray` | 镇压阵 | 玄金符箓 | 3×3 地面阵法弹幕 |
| `SealRecoveryArray` | 回生阵 | 古木阵书 | 5×5 地面阵法弹幕 |

> 肉后封印师阵法弹幕 ID 在对应 Boss 开发前注册。

---

*本文档为所有内部 ID 的权威来源。新增内容必须先在此注册，再写入 `design/content/items/overview.md` / `design/content/items/drop-tables.md` / `design/content/worldgen/overview.md`。*

