# KingAdventure

一个用 **Unity 2022.3 LTS** 制作的 2D 横版动作平台游戏 demo：像素风主角、三种敌人、战斗与技能、血蓝 UI、背包与掉落物、完整胜负流程。

美术素材来自 Ansimuz 的 **Sunny Land** 像素素材包（授权见 `Assets/ThirdParty/SunnyLand/public-license.pdf` 对应的素材包说明）。

---

## 技术栈

| 类别 | 使用 |
|---|---|
| 引擎 | Unity *（2D 模板） |
| 语言 | C# |
| 渲染 | Built-in 渲染管线，2D 精灵（SpriteRenderer） |
| 物理 | Physics2D（Rigidbody2D、BoxCollider2D、Raycast、OverlapBox/Circle） |
| UI | UGUI（Canvas、Image、Button、Text），Canvas Scaler 自适应 1920×1080 |
| 数据 | `ScriptableObject`（`EnemyData`） |
| 场景 | `SceneManager` 场景切换 |
| 输入 | 旧版 Input Manager（`Input.GetAxisRaw`、`Input.GetKeyDown`） |

没有引入第三方框架/插件，只用了 Unity 自带的 `com.unity.feature.2d`、`com.unity.ugui` 等内置包。

---

## 如何运行

1. 用 Unity 2022.3 打开工程目录 `KingAdventure`
2. 打开 `Assets/Scenes/MainMenu.unity`，点击 Play
3. 在菜单里点「开始游戏」，进入 `Level01`

`Project Settings → Build Settings` 里的场景顺序：

```
MainMenu  →  SampleScene  →  Level01
```

---

## 操作方式

| 按键 | 功能 |
|---|---|
| `A` / `D`（或左右方向键） | 左右移动 |
| `K` | 跳跃（可二段跳） |
| `J` | 普通攻击（不耗蓝） |
| `L` | 闪现（消耗 30 蓝，有冷却） |
| `S` | 捡起地上的药剂（1.5 格内最近的） |
| 鼠标左键 | 点击 HUD「背包」按钮打开/收起背包；点击格子使用药剂 |

---

## 功能说明

### 1. 主菜单（`MainMenu` 场景）

- 直接使用游戏内背景素材合成的全屏背景（天空 + 丛林 + 地形 + 道具 + 主角）
- 一个「开始游戏」按钮，点击加载 `Level01`
- 带 `EventSystem`，鼠标可点击

### 2. 角色控制（`PlayerControl.cs`）

- `Rigidbody2D` 驱动移动与跳跃，`BoxCollider2D` 负责碰撞
- **二段跳**：`maxAirJump = 1`
- **土狼时间**：离开平台后 `0.1s` 内仍可起跳
- **跳跃缓冲**：落地前 `0.12s` 按跳，落地瞬间自动起跳
- 朝向翻转（`SpriteRenderer.flipX`）
- 移速加成接口 `ApplySpeedBoost()`（喝速度药剂时调用）

### 3. 战斗与技能（`PlayerSkill.cs`）

- **J 普攻**：在角色前方用 `Physics2D.OverlapBoxAll` 检测敌人，命中后调用 `Enemy.TakeDamage`，不耗蓝
- **L 闪现**：用 `Physics2D.BoxCast` 检测前方障碍，向前移动，**消耗 30 蓝**；蓝量不足或冷却中则无法释放
- 两个技能各自有独立冷却（`Cooldown` 类，`CooldownManager.cs`）
- 选中角色时 Scene 视图显示红色攻击范围线框（`OnDrawGizmosSelected`）

### 4. 生命、蓝量与 HUD（`PlayerHealth.cs`、`PlayerHUD.cs`）

- 生命上限 30，蓝量上限 100，每秒回蓝 10
- 受到敌人接触伤害：扣血、进入 `1s` 无敌、被击退（`TakeDamage`）
- 掉到地图下方（`fallDeathY = -8`）直接死亡
- 左上角 HUD：血条（红）+ 蓝条（蓝），通过 `OnHealthChanged` / `OnManaChanged` 事件刷新
- 血条、蓝条均使用 `Image.fillAmount` 显示比例

### 5. 敌人

三种敌人各有独立脚本，均由预制体生成：

| 敌人 | 脚本 | 行为 |
|---|---|---|
| 青蛙 | `Frog.cs` | 左右巡逻，撞到墙或走到平台边缘时转身 |
| 负鼠 | `Opossum.cs` | 左右巡逻，撞墙/边缘转身（速度更快） |
| 老鹰 | `Eagle.cs` | 在出生点附近悬浮 → 玩家进入范围后俯冲 → 脱战后飞回原位 |

- 墙/边缘检测基于**身体碰撞体的 Bounds**，避免检测点错位
- 身体碰撞体（非 Trigger）负责与地面碰撞；另有一个 Trigger 判定体用于伤害
- `Enemy.cs`：生命值、受伤、死亡、掉落
- `EnemyHealthBar.cs`：根据 `OnHealthChange` 事件刷新敌人血条
- `EnemyData.cs`（ScriptableObject）：存放血量、伤害、速度等数据

### 6. 敌人管理与对象池（`EnemyManager.cs`）

- 注册表：`Register` / `Unregister` 维护存活敌人列表，`AliveCount` 供胜利判定使用
- **对象池**：按预制体预热固定数量，`Spawn` 复用、`Despawn` 回收，避免频繁 `Instantiate/Destroy`
- **距离裁剪**：`UpdateEnemies` 只对玩家 `activeRadius` 范围内的敌人调用 `Tick`，并限制每帧最多 `maxTickPerFrame` 个
- 当前三只敌人的 AI 在各自脚本的 `FixedUpdate` 中运行；`Enemy.Tick` 预留给以后统一调度

### 7. 掉落与背包（`PotionPickup.cs`、`Backpack.cs`）

- 敌人死亡时在地面随机掉落一瓶药剂（50% 回血 / 50% 速度），会向下检测地面落到地面高度
- 玩家靠近后按 `S` 捡起最近的药剂
- 背包面板 **4×4 共 16 格**：
  - 相同药剂叠加到同一格，右下角显示数量
  - 最多同时存在 16 种不同堆叠
  - 点击格子使用：回血药恢复 30 血（满血不消耗），速度药移速 ×1.5 持续 5 秒
- 背包按钮位于 HUD 左上角血蓝条下方

### 8. 胜负流程（`GameEndUI.cs`）

- 所有敌人死亡（`EnemyManager.AliveCount == 0`）→ 弹出 **胜利面板**
- 玩家血量归零或掉出地图 → 弹出 **失败面板**
- 面板弹出时 `Time.timeScale = 0` 冻结游戏
- 每个面板有「重新开始」（重载当前场景）和「返回主菜单」（加载 `MainMenu`）

### 9. 相机

- `CameraFollow.cs` 平滑跟随玩家，可限制左右边界

---

## 项目结构

```
Assets/
├─ Scenes/
│  ├─ MainMenu.unity          主菜单
│  ├─ Level01.unity           关卡
│  └─ SampleScene.unity       默认示例场景（未使用）
├─ Scripts/
│  ├─ Player/
│  │  ├─ PlayerControl.cs     移动、跳跃、土狼时间、跳跃缓冲、加速
│  │  ├─ PlayerSkill.cs       J 普攻、L 闪现（耗蓝）
│  │  ├─ PlayerHealth.cs      生命、蓝量、受伤、击退、死亡
│  │  ├─ PlayerHUD.cs         血条/蓝条 UI 刷新
│  │  ├─ Cooldown.cs          SkillType 枚举 + CooldownManager 骨架
│  │  └─ CooldownManager.cs   Cooldown 冷却计时器
│  ├─ Enemy/
│  │  ├─ Enemy.cs             敌人基类：血量、受伤、死亡、掉落
│  │  ├─ EnemyData.cs         ScriptableObject 数据
│  │  ├─ EnemyManager.cs      对象池、注册表、距离裁剪
│  │  ├─ EnemyHealthBar.cs    敌人血条
│  │  ├─ Frog.cs              青蛙巡逻
│  │  ├─ Opossum.cs           负鼠巡逻
│  │  ├─ Eagle.cs             老鹰俯冲 AI
│  │  └─ IgnorePlayerCollision.cs  忽略玩家与敌人身体的物理碰撞
│  ├─ UI/
│  │  ├─ Backpack.cs          4×4 背包、拾取、使用药剂
│  │  ├─ PotionPickup.cs      地面掉落物
│  │  ├─ GameEndUI.cs         胜利/失败面板
│  │  └─ MainMenu.cs          开始游戏按钮
│  └─ Camera/
│     └─ CameraFollow.cs      相机跟随
├─ Prefabs/
│  └─ Enemies/                Enemy_Frog / Enemy_Opossum / Enemy_Eagle / EnemyHealthBar
├─ Data/                      Frog.asset / Opossum.asset / Eagle.asset
├─ UI/
│  ├─ HealthBar/              血条素材
│  ├─ Items/                  药剂图标
│  └─ MainMenu/               主菜单背景与按钮
└─ ThirdParty/SunnyLand/      像素素材包（角色、环境、道具、特效）
```

---

## 可调参数（Inspector）

| 组件 | 字段 | 默认值 | 说明 |
|---|---|---|---|
| PlayerControl | Speed | 5 | 移动速度 |
| PlayerControl | Jump Force | 10 | 跳跃初速度 |
| PlayerControl | Max Air Jump | 1 | 空中可跳次数（1 = 二段跳） |
| PlayerControl | Jump Buffer Time | 0.12 | 跳跃预输入时间 |
| PlayerControl | Coyote Time | 0.1 | 离地宽限时间 |
| PlayerHealth | Max Health | 30 | 生命上限 |
| PlayerHealth | Max Mana | 100 | 蓝量上限 |
| PlayerHealth | Fall Death Y | -8 | 掉落到该 y 以下死亡 |
| PlayerSkill | Mana Cost L | 30 | 闪现耗蓝 |
| Backpack | Heal Amount | 30 | 回血药剂回复量 |
| Backpack | Speed Multiplier / Duration | 1.5 / 5 | 速度药剂效果 |
| EnemyManager | Active Radius | 25 | 敌人 AI 激活半径 |
| EnemyManager | Max Tick Per Frame | 200 | 每帧最多驱动敌人数 |

