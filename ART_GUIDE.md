# 美术资源规范书 / Art Asset Specification (v0.1 – v1.0)

本清单用于指导正式美术替换（可直接发给 Claude / GPT 或画师）。
项目内已内置全套精确尺寸的占位图，**只要按相同文件名和尺寸覆盖对应 PNG，再重新导出 `.pck` 即可进游戏生效，无需改代码。**

---

## 通用画风与技术要求

- **风格**：用《杀戮尖塔 2》的暗黑手绘奇幻笔触（粗墨线、厚涂质感、偏暗高对比配色）**重新诠释**希腊冥府角色，**不要**照搬 Supergiant 原画。
- **格式**：全部使用 **PNG（RGBA，8-bit）**。
- **朝向（重要）**：所有敌人立绘在战斗界面位于右侧，必须**面朝左侧**（面向玩家）。
- **构图**：敌人立绘脚底紧贴画布底部约 `90%` 处，留少量四周空白避免被裁切，**透明背景**。
- **无文字**：正式图请去掉占位图上的英文名称与尺寸标签。

---

## 一、v0.1 塔尔塔罗斯（第 1 幕）

### 1.1 敌人与 Boss 立绘（透明背景，面朝左）

| 文件路径（相对项目根目录） | 角色 | 推荐尺寸 | 主色与视觉关键词 |
|---|---|---|---|
| `UnderworldIncursion/images/monsters/numbskull.png` | 骷髅头 Numbskull | `512 × 512` | 漂浮冥火骷髅，幽绿鬼火、裂纹头骨、张嘴冲撞 |
| `UnderworldIncursion/images/monsters/wretched_pest.png` | 恶魂小鬼 Wretched Pest | `512 × 512` | 墨纪拉召唤的冥界小恶灵，紫黑烟雾躯体、发光爪牙 |
| `UnderworldIncursion/images/monsters/wretched_thug.png` | 恶魂打手 Wretched Thug | `768 × 768` | 魁梧兜帽冥魂，扛巨大石质/青铜重锤，蓝灰暗影长袍 |
| `UnderworldIncursion/images/monsters/wretched_sneak.png` | 恶魂刺客 Wretched Sneak | `768 × 768` | 瘦削潜行冥魂，黑紫斗篷、半隐入雾、双持匕首 |
| `UnderworldIncursion/images/monsters/armored_thug.png` | 装甲恶魂打手（精英） | `768 × 768` | 身披厚重**黄金冥府板甲**的巨锤恶魂 |
| `UnderworldIncursion/images/monsters/megaera.png` | 墨纪拉 Megaera（Boss） | `1024 × 1024` | 单翼暗紫复仇女神，长鞭缠绕幽紫冥火、冷峻神情 |
| `UnderworldIncursion/images/monsters/alecto.png` | 阿勒克托 Alecto（Boss） | `1024 × 1024` | 猩红狂暴复仇女神，尖刺骨鞭与匕首、血红烈焰 |
| `UnderworldIncursion/images/monsters/tisiphone.png` | 提西福涅 Tisiphone（Boss） | `1024 × 1024` | 青碧死雾复仇女神，苍白面具感、幽绿锁链短鞭 |

### 1.2 事件插图（横幅，不透明背景）

| 文件路径 | 事件 | 推荐尺寸 | 画面构图 |
|---|---|---|---|
| `UnderworldIncursion/images/events/chaos_gate.png` | 混沌之门 | `1920 × 900` | 石地板裂开深紫虚空裂隙，内有星云、巨眼与几何符文 |
| `UnderworldIncursion/images/events/sisyphus_and_bouldy.png` | 西西弗斯与巨石 | `1920 × 900` | 微笑的络腮胡旅人靠在带浅淡笑脸纹路的巨大圆石旁 |

### 1.3 能力、遗物与 UI 图标

- **能力图标**（小 `64 × 64`：`images/powers/`，大 `256 × 256`：`images/powers/big/`）：
  - `underworld_armor_power.png`（冥府护甲：裂纹金边盾牌）
  - `lurk_power.png`（潜伏：紫黑雾中半隐眼睛）
  - `fury_rage_power.png`（怒火：燃烧猩红漩涡）
  - `murderers_mark_power.png`（谋杀印记：幽绿准星与滴血匕首）
  - `extreme_measures_power.png`（极端手段：三翼交叉紫金徽记）
- **遗物图标**（`94 × 94` 彩色、`94 × 94` 白色 `_outline.png`、`256 × 256` `big/`）：
  - `bouldys_friendship.png`（巨石的友谊：友善微笑圆石）
  - `chaos_pact.png`（混沌之契，5 种共用：虚空之眼紫黑卵石）
- **Mod 封面与 Boss UI**：
  - `UnderworldIncursion/mod_image.png`（`420 × 420`）
  - `UnderworldIncursion/images/ui/furies_boss_icon.png` + `_outline.png`（`352 × 300`）
  - `UnderworldIncursion/images/ui/furies_boss.png` + `_outline.png`（`88 × 88`）

---

## 二、v0.2 阿斯福德（第 2 幕）

### 2.1 敌人、精英与 Boss 立绘（透明背景，面朝左）

| 文件路径（相对项目根目录） | 角色 | 推荐尺寸 | 主色与视觉关键词 |
|---|---|---|---|
| `UnderworldIncursion/images/monsters/bloodless_bomber.png` | 骸骨投弹手 | `768 × 768` | 焦黑骸骨战士，手捧发光熔岩球、火星四溅 |
| `UnderworldIncursion/images/monsters/bloodless_lout.png` | 跃击骸骨 | `768 × 768` | 巨型裂骨蛮汉，双拳包裹岩浆裂纹、前倾蓄力姿势 |
| `UnderworldIncursion/images/monsters/dracon.png` | 烈焰魔龙 | `768 × 768` | 盘踞岩浆中的赤金蛇龙，张口喷射火星 |
| `UnderworldIncursion/images/monsters/megagorgon.png` | 巨型美杜莎（精英） | `768 × 768` | 戴黄金甲饰的巨型蛇发漂浮头颅，翡翠石化双眸 |
| `UnderworldIncursion/images/monsters/skull_crusher.png` | 碎颅巨柱（精英） | `768 × 768` | 刻满骷髅浮雕的悬浮黑曜石方柱，底部燃岩浆 |
| `UnderworldIncursion/images/monsters/charon.png` | 冥河船夫·卡戎（隐藏精英） | `1024 × 1024` | 宽大黑紫斗篷、金帽檐遮面、手持巨型紫焰船桨 |
| `UnderworldIncursion/images/monsters/bone_hydra.png` | 骨九头蛇·勒妮（Boss） | `1024 × 1024` | 巍峨白骨龙首与长颈，眼眶燃熔岩红光，背生骨刺 |
| `UnderworldIncursion/images/monsters/hydra_magma_head.png` | 熔岩分头（召唤） | `512 × 512` | 炽红熔岩裂纹骨蛇头 |
| `UnderworldIncursion/images/monsters/hydra_venom_head.png` | 毒雾分头（召唤） | `512 × 512` | 幽紫毒焰骨蛇头（可由主分头调色衍生） |
| `UnderworldIncursion/images/monsters/hydra_slammer_head.png` | 猛击分头（召唤） | `512 × 512` | 厚重骨甲撞角蛇头（可由主分头调色衍生） |

### 2.2 事件插图（`1920 × 900`，不透明背景）

| 文件路径 | 事件 | 画面构图 |
|---|---|---|
| `UnderworldIncursion/images/events/eurydices_kitchen.png` | 欧律狄刻的炖锅 | 熔岩山洞中温馨的小灶台，橡树叶宁芙搅拌冒金光的炖锅 |
| `UnderworldIncursion/images/events/charons_stash.png` | 卡戎的钱袋 | 紫雾冥河岸边无人小舟，船头放着闪亮冥币袋与紫光船桨 |

### 2.3 卡牌卡面（小 `250 × 190`：`images/card_portraits/`，大 `1000 × 760`：`images/card_portraits/big/`）

| 文件名 | 卡牌 | 画面意象 |
|---|---|---|
| `magma.png` | 熔岩（状态牌） | 龟裂黑曜石中翻涌的滚烫橙红岩浆与火星 |
| `longing.png` | 眷恋（诅咒牌） | 暗紫薄雾中枯萎的金色石榴与断弦竖琴 |

### 2.4 能力、遗物与 Boss UI 图标

- **能力图标**（小 `64 × 64` + 大 `256 × 256`）：
  - `hydra_regrowth_power.png`（再生之首：断颈处萌发的新生蛇首）
  - `hydra_shell_power.png`（无敌甲壳：白骨龟甲护盾）
  - `ferrymans_toll_power.png`（渡船人之怒：冥币与紫光船桨）
  - `hydra_magma_head_power.png` / `hydra_venom_head_power.png` / `hydra_wave_head_power.png` / `hydra_fury_head_power.png`（可画 1 张九头蛇徽记底图后分别调成红/紫/蓝/橙四色！）
- **遗物图标**（`94 × 94` + `_outline.png` + `256 × 256` `big/`）：
  - `charons_loyalty_card.png`（卡戎的会员卡：紫金纹路冥界石板令牌）
  - `golden_leaf_aroma.png`（金叶余香：发光金橡叶与木碗）
- **骨九头蛇 Boss UI 图标**：
  - `UnderworldIncursion/images/ui/bone_hydra_boss_icon.png` + `_outline.png`（`352 × 300`）
  - `UnderworldIncursion/images/ui/bone_hydra_boss.png` + `_outline.png`（`88 × 88`）

---

## 三、v0.3 极乐世界（第 3 幕）

### 3.1 敌人、精英与 Boss 立绘（透明背景，面朝左）

| 文件路径（相对项目根目录） | 角色 | 推荐尺寸 | 主色与视觉关键词 |
|---|---|---|---|
| `UnderworldIncursion/images/monsters/soul_orb.png` | 游离魂球（复活核心） | `512 × 512` | 漂浮的青蓝发光魂球，内部有凝视瞳孔与金色星环 |
| `UnderworldIncursion/images/monsters/flamewheel.png` | 火焰战车 | `512 × 512` | 冒火星的迷你青铜独轮战车，轮轴嵌着烈焰骷髅 |
| `UnderworldIncursion/images/monsters/greatshield_exalted.png` | 极乐大盾兵 | `768 × 768` | 青金盔甲英魂重盾手，举着刻有桂冠纹路的巨盾 |
| `UnderworldIncursion/images/monsters/brightbow_exalted.png` | 极乐弓手 | `768 × 768` | 碧青披风英魂射手，拉满发光翡翠长弓 |
| `UnderworldIncursion/images/monsters/asterius.png` | 阿斯忒里俄斯（精英/Boss 共用） | `1024 × 1024` | 威严雄壮的米诺陶洛斯，肩扛双面黄金巨斧、青铜护肩 |
| `UnderworldIncursion/images/monsters/theseus.png` | 忒修斯（Boss） | `1024 × 1024` | 傲慢的黄金羽冠英雄，手持镀金圆盾与长矛、青碧战袍 |

### 3.2 事件插图（`1920 × 900`，不透明背景）

| 文件路径 | 事件 | 画面构图 |
|---|---|---|
| `UnderworldIncursion/images/events/patroclus.png` | 帕特洛克勒斯 | 雾霭缭绕的碧青忘川河岸，倦怠古希腊战士坐在石阶上，身旁摆着长矛与金杯 |

### 3.3 能力、遗物与 Boss UI 图标

- **能力图标**（小 `64 × 64` + 大 `256 × 256`）：
  - `exalted_soul_power.png`（英魂重生：青蓝魂球与桂冠）
  - `phalanx_power.png`（正面格挡：倾斜反光的金边巨盾）
  - `champions_fury_power.png`（冠军之怒：交叉的巨斧与长矛燃起金焰）
  - `aegis_guard_power.png`（神盾护体：发光雅典娜神盾纹章）
- **遗物图标**（`94 × 94` + `_outline.png` + `256 × 256` `big/`）：
  - `kiss_of_styx.png`（冥河之吻：红金双色冥河圣杯 / 死里逃生印记）
  - `spear_of_achilles.png`（阿喀琉斯的长矛：青铜桂冠长矛矛尖）
- **双子冠军 Boss UI 图标**：
  - `UnderworldIncursion/images/ui/champions_boss_icon.png` + `_outline.png`（`352 × 300`：牛头双角与英雄羽冠徽章）
  - `UnderworldIncursion/images/ui/champions_boss.png` + `_outline.png`（`88 × 88`）

---

## 四、v1.0 冥王哈迪斯 & 刑罚契约

### 4.1 终极 Boss 与召唤物立绘（透明背景，面朝左）

| 文件路径（相对项目根目录） | 角色 | 推荐尺寸 | 主色与视觉关键词 |
|---|---|---|---|
| `UnderworldIncursion/images/monsters/lord_hades.png` | 冥王·哈迪斯（终极 Boss） | `1024 × 1024` | 巍峨黑红长袍与骷髅肩甲、燃焰月桂金冠与浓须、斜持红金双叉戟「吉加罗斯」 |
| `UnderworldIncursion/images/monsters/hades_skull_bomb.png` | 冥火骷髅炸弹（召唤） | `512 × 512` | 黑曜石烈焰骷髅头，眼眶与裂纹渗出赤橙岩浆火光、拖着火尾 |
| `UnderworldIncursion/images/monsters/stygian_urn.png` | 冥河魔瓮（召唤） | `512 × 512` | 龟裂的翠绿双耳古希腊魔瓮，瓮口涌出幽绿冥魂火焰 |

### 4.2 能力、刑罚契约词条与 Boss UI 图标

- **能力图标**（小 `64 × 64`：`images/powers/`，大 `256 × 256`：`images/powers/big/`）：
  - `hades_rebirth_power.png`（冥王不屈：燃焰金冠骷髅 / 冥王徽记）
  - `boiling_blood_power.png`（沸腾之血：灼热猩红菱形血石）
  - `urn_explosion_power.png`（冥魂爆裂：碎裂迸发绿焰的魔瓮）
- **刑罚契约词条图标**（`128 × 128`，透明背景，统一暗红八角契约火漆风格，存放于 `UnderworldIncursion/images/modifiers/`）：
  - `extreme_measures_modifier.png`（极端手段：三叉王冠与双叉戟纹章）
  - `hard_labor_modifier.png`（强硬劳工：交叉染血利刃）
  - `tight_deadline_modifier.png`（紧迫时限：燃烧沙漏）
  - `benefits_package_modifier.png`（福利保障：带角黄金精英头骨）
  - `convenience_fee_modifier.png`（物价飞涨：涨价冥币与上扬红箭）
- **冥王哈迪斯 Boss UI 图标**：
  - `UnderworldIncursion/images/ui/hades_boss_icon.png` + `_outline.png`（`352 × 300`：冥王双叉戟与骷髅徽章）
  - `UnderworldIncursion/images/ui/hades_boss.png` + `_outline.png`（`88 × 88`）

---

## 五、替换后调整立绘缩放/位置（可选）

如果换上正式立绘后觉得敌人站位偏高、偏低或尺寸偏大，直接编辑对应 `.tscn` 文件（如 `UnderworldIncursion/scenes/creature_visuals/lord_hades.tscn`）里的：
- `Visuals` 的 `scale` 和 `position`
- `IntentPos`（敌人意图图标头顶位置）
- `Bounds`（鼠标悬停判定框）
