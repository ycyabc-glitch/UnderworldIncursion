# 美术资源规范书 / Art Asset Specification (v0.1)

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

## 1. 敌人与 Boss 立绘（透明背景，面朝左）

| 文件路径（相对项目根目录） | 角色 | 推荐尺寸 | 主色与视觉关键词 |
|---|---|---|---|
| `UnderworldIncursion/images/monsters/numbskull.png` | 骷髅头 Numbskull | `512 × 512` | 漂浮的冥火骷髅，幽绿鬼火、裂纹头骨、张嘴冲撞姿势 |
| `UnderworldIncursion/images/monsters/wretched_pest.png` | 恶魂小鬼 Wretched Pest | `512 × 512` | 墨纪拉召唤的冥界小恶灵，紫黑烟雾躯体、发光爪牙 |
| `UnderworldIncursion/images/monsters/wretched_thug.png` | 恶魂打手 Wretched Thug | `768 × 768` | 魁梧兜帽冥魂，扛着巨大石质/青铜重锤，蓝灰暗影长袍 |
| `UnderworldIncursion/images/monsters/wretched_sneak.png` | 恶魂刺客 Wretched Sneak | `768 × 768` | 瘦削潜行冥魂，黑紫斗篷、半隐入雾中、双持匕首 |
| `UnderworldIncursion/images/monsters/armored_thug.png` | 装甲恶魂打手（精英） | `768 × 768` | 身披厚重**黄金冥府板甲**的巨锤恶魂，甲胄泛冷金光泽 |
| `UnderworldIncursion/images/monsters/megaera.png` | 墨纪拉 Megaera（Boss） | `1024 × 1024` | 单翼暗紫复仇女神，长鞭缠绕幽紫冥火、冷峻神情 |
| `UnderworldIncursion/images/monsters/alecto.png` | 阿勒克托 Alecto（Boss） | `1024 × 1024` | 猩红狂暴复仇女神，尖刺骨鞭与匕首、血红烈焰与疯笑 |
| `UnderworldIncursion/images/monsters/tisiphone.png` | 提西福涅 Tisiphone（Boss） | `1024 × 1024` | 青碧死雾复仇女神，苍白面具感面容、幽绿锁链短鞭、死灵雾气 |

---

## 2. 事件插图（横幅，不透明背景）

| 文件路径 | 事件 | 推荐尺寸 | 画面构图 |
|---|---|---|---|
| `UnderworldIncursion/images/events/chaos_gate.png` | 混沌之门 | `1920 × 900` | 尖塔石地板裂开一道深紫虚空裂隙，裂隙内漂浮星云、古老巨眼与几何符文 |
| `UnderworldIncursion/images/events/sisyphus_and_bouldy.png` | 西西弗斯与巨石 | `1920 × 900` | 微笑的络腮胡旅人靠在一块带浅淡笑脸纹路的巨大圆石旁，温暖火把光映照冥界石墙 |

---

## 3. 能力图标（透明背景，简洁高辨识度）

每个能力需要一大一小两张（可先画 `256 × 256`，再等比缩小成 `64 × 64`）：

| 小图标 (`64 × 64`) | 大图标 (`256 × 256`) | 能力 | 图标意象 |
|---|---|---|---|
| `.../images/powers/underworld_armor_power.png` | `.../images/powers/big/underworld_armor_power.png` | 冥府护甲 | 裂纹中的金边冥界盾牌 |
| `.../images/powers/lurk_power.png` | `.../images/powers/big/lurk_power.png` | 潜伏 | 紫黑烟雾中半隐的兜帽与眼睛 |
| `.../images/powers/fury_rage_power.png` | `.../images/powers/big/fury_rage_power.png` | 怒火 | 燃烧的猩红漩涡 / 怒焰面纹 |
| `.../images/powers/murderers_mark_power.png` | `.../images/powers/big/murderers_mark_power.png` | 谋杀印记 | 幽绿十字准星与滴血匕首印记 |
| `.../images/powers/extreme_measures_power.png` | `.../images/powers/big/extreme_measures_power.png` | 极端手段 | 三翼交叉的紫金冥界徽记 |

---

## 4. 遗物图标（透明背景）

每件遗物包含 3 张：`94 × 94` 彩色图标、`94 × 94` 白色轮廓图（`_outline.png`）、`256 × 256` 高清图（`big/`）：

| 遗物 | 彩色 (`94 × 94`) | 轮廓 (`94 × 94`) | 高清 (`256 × 256`) | 图标意象 |
|---|---|---|---|---|
| 巨石的友谊 | `.../images/relics/bouldys_friendship.png` | `..._outline.png` | `.../big/bouldys_friendship.png` | 带极淡友善微笑石纹的圆石 |
| 混沌之契（5 种共用） | `.../images/relics/chaos_pact.png` | `..._outline.png` | `.../big/chaos_pact.png` | 悬浮着一只虚空之眼的紫黑卵石 |

---

## 5. UI 图标与 Mod 封面

| 文件路径 | 用途 | 推荐尺寸 | 说明 |
|---|---|---|---|
| `UnderworldIncursion/mod_image.png` | Mod 管理器封面 | `420 × 420` | 冥府裂隙与三女神剪影，暗紫+暗金主题 |
| `UnderworldIncursion/images/ui/furies_boss_icon.png` | 地图 Boss 节点图标 | `352 × 300` | 透明背景，复仇女神双翼+骷髅徽章 |
| `UnderworldIncursion/images/ui/furies_boss_icon_outline.png` | 地图 Boss 节点外框 | `352 × 300` | 透明背景，同轮廓白色线条 |
| `UnderworldIncursion/images/ui/furies_boss.png` | 历程记录 Boss 图标 | `88 × 88` | 透明背景，Boss 节点图标缩略版 |
| `UnderworldIncursion/images/ui/furies_boss_outline.png` | 历程记录 Boss 外框 | `88 × 88` | 透明背景，同轮廓白色线条 |

---

## 6. 替换后调整立绘缩放/位置（可选）

如果换上正式立绘后觉得敌人站位偏高、偏低或尺寸偏大，直接编辑对应 `.tscn` 文件（如 `UnderworldIncursion/scenes/creature_visuals/megaera.tscn`）里的：
- `Visuals` 的 `scale` 和 `position`
- `IntentPos`（敌人意图图标头顶位置）
- `Bounds`（鼠标悬停判定框）
