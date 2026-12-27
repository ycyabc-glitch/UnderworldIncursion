# 冥府入侵 / Underworld Incursion

《杀戮尖塔 2》（Slay the Spire 2）×《哈迪斯》（Hades）联动内容 Mod，为尖塔带来来自冥界的敌人、Boss 与经典事件。

> 与现有 Mod [Hades Ancients](https://www.nexusmods.com/slaythespire2/mods/1178)（奥林匹斯众神作为先古之民）互补，可同时启用。

---

## v0.1 MVP 内容一览（第一幕 · 塔尔塔罗斯）

### 敌人与遭遇（出现于第一幕：密林 Overgrowth 与暗港 Underdocks）
- **弱敌遭遇「塔尔塔罗斯前哨」**：骷髅头 ×3
- **普通遭遇「塔尔塔罗斯巡逻」**：恶魂打手 ×1 + 骷髅头 ×2
- **普通遭遇「暗巷伏击」**：恶魂刺客 ×2（拥有新能力「潜伏」：下次攻击伤害减半）
- **精英遭遇「装甲恶魂打手」**：开局带有「冥府护甲」（不随回合消失的格挡，击破即眩晕 1 回合）
- **Boss 遭遇「复仇三女神」**（每局随机出现一位）：
  - **墨纪拉 Megaera**：鞭笞 + 冥火（塞灼伤）+ 怒视；血量 ≤ 50% 进入二阶段，召唤 2 只恶魂小鬼并将鞭笞强化为 3 段
  - **阿勒克托 Alecto**：受击叠「怒火」，满 10 层立刻切换意图施放「血怒」5×5，惩罚多段连击
  - **提西福涅 Tisiphone**：施加递增伤害的「谋杀印记」，单回合对其造成 ≥ 20 未格挡伤害即可净化；未净化时「断罪」伤害翻倍
  - **极端手段（最高进阶 A10，或于 Mod 设置中常驻开启）**：第 3 与第 6 回合由另外两位姐妹的虚影各出手助阵一次

### 事件与遗物
- **混沌之门**（任意幕）：扣 6 生命，从 2 个随机「混沌之契」中选 1（熬过 3 场诅咒战斗后兑现丰厚奖励：额外选牌 / 随机遗物 / +10 最大生命 / +150 金币 / 随机升级 3 张牌）
- **西西弗斯与巨石**（第 1–2 幕）：回复 30% 最大生命 / 80 金币 / 升级 1 张牌 / 与巨石打招呼获得彩蛋遗物「巨石的友谊」（战斗开始 +1 格挡）

### Mod 设置（通过 BaseLib 设置菜单配置）
- **第一幕仅出现冥府遭遇**（默认关闭，关闭时与原版池混合）
- **始终启用复仇女神「极端手段」**（默认关闭，关闭时仅最高进阶触发）

---

## 本地编译与运行指南

### 前置条件
1. 已通过 Steam 安装 **Slay the Spire 2** 与前置 Mod **[BaseLib](https://github.com/Alchyr/BaseLib-StS2/releases)**（≥ v3.4.0，放入 `Slay the Spire 2/mods/BaseLib/`）
2. 安装 **.NET 9 SDK**（或更高版本）
3. 安装 **Godot / MegaDot 4.5.1 (.NET 版)**（注意：必须为 `4.5.1`，更高版本导出的 `.pck` 游戏无法加载）

### 编译步骤
1. 将 `Directory.Build.props.template` 复制为 `Directory.Build.props`，填入本机 `GodotPath`（以及如果未自动识别 Steam 路径，取消注释并填写 `Sts2Path`）。
2. 编译 C# 代码并自动复制 `.dll`、`.pdb`、`.json` 到游戏 `mods/UnderworldIncursion/` 目录：
   ```bash
   dotnet build
   ```
3. 导出 Godot 资源包 `.pck` 到游戏 `mods/UnderworldIncursion/` 目录：
   ```bash
   dotnet publish
   ```
   （也可以在 Godot 4.5.1 编辑器中打开 `project.godot`，选择 `Project -> Export -> BasicExport -> Export PCK/ZIP` 导出为 `UnderworldIncursion.pck`。）
4. 启动《杀戮尖塔 2》，在 Mod 列表中启用 `BaseLib` 与 `UnderworldIncursion` 即可游玩！

---

## 替换正式美术

项目自带全套占位图以确保开箱即用。需要替换正式美术时，请查阅 [ART_GUIDE.md](./ART_GUIDE.md) 中列出的精确路径与尺寸，覆盖对应 PNG 后重新运行 `dotnet publish` 即可。

---

## 路线图

- [x] **v0.1**：塔尔塔罗斯（第一幕）敌人、精英、复仇三女神 Boss、混沌之门与西西弗斯事件
- [ ] **v0.2**：阿斯福德（第二幕）敌人、骨九头蛇 Boss、欧律狄刻与卡戎事件
- [ ] **v0.3**：极乐世界（第三幕）敌人、忒修斯 & 阿斯忒里俄斯双人 Boss、帕特洛克勒斯事件
- [ ] **v0.4**：《哈迪斯 2》赫卡忒、斯库拉与塞壬乐队、克洛诺斯等
- [ ] **v1.0**：隐藏终极 Boss 冥王哈迪斯 & 刑罚契约难度修正
