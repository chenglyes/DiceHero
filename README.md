# Dice Hero · 命运之轮

<p align="center">
  <b>把桌游《Space Base》式 12 卡位骰子引擎，改造成一场单机 Boss 战。</b><br/>
  <i>A 12-slot dice-engine roguelite prototype built in Unity for a company Game Jam.</i>
</p>

<p align="center">
  <img alt="Unity 2022.3 LTS" src="https://img.shields.io/badge/Unity-2022.3%20LTS-black?logo=unity&logoColor=white"/>
  <img alt="C%23" src="https://img.shields.io/badge/C%23-Unity-512BD4?logo=csharp&logoColor=white"/>
  <img alt="License" src="https://img.shields.io/badge/license-MIT%20(code)-blue"/>
  <img alt="Status" src="https://img.shields.io/badge/status-Game%20Jam%20prototype-orange"/>
</p>

> **给招聘方的一句话**：这是一个“完成度优先”的 Unity 客户端原型，重点展示状态机、事件总线、UI 框架、数据驱动配置与 Editor 工具，而不是一个商业级完整游戏。
>
> **English abstract** — Dice Hero is a turn-based single-player dice-engine prototype built with **Unity 2022.3 LTS** and **C#** during a company Game Jam. Each turn you roll two d6 and either activate the two matching card slots **separately** or **combine** them into one sum slot. Purchased cards become part of a 12-slot engine, while enemy dice trigger the player's passive cards — a boss-fight reinterpretation of the tabletop game *Space Base*. The codebase focuses on a small but complete client architecture: a state-machine game loop, a typed event bus, a cached UGUI framework, JSON-driven content, and a string-to-ability factory.

---

## 截图

| 标题界面 | 选择职业 |
| :---: | :---: |
| ![](docs/screenshots/01-title.png) | ![](docs/screenshots/02-profession.png) |

| 12 卡位战场 | 两骰“分开 / 合成” |
| :---: | :---: |
| ![](docs/screenshots/03-battlefield.png) | ![](docs/screenshots/04-dice-choice.png) |

| 商店（按稀有度分档） |
| :---: |
| ![](docs/screenshots/05-shop.png) |

> 标题页的“我美术呢？”是 Game Jam 的自嘲；美术与数值均为原型阶段占位。

---

## 项目速览

| 项目 | 内容 |
| --- | --- |
| 类型 | 单机回合制骰子构筑 + Boss 战 |
| 引擎 | Unity **2022.3.62f3c1**（2022.3 LTS） |
| 语言 | C# |
| 周期 | 公司 Game Jam（2024） |
| 代码规模 | 46 个自写脚本 / 约 **3,300 行**（不含 DOTween） |
| 内容量 | 12 个卡位、132 条卡牌配置、33 种能力、3 个职业、2 个 Boss |
| 我的职责 | 程序实现：战斗、商店、骰子、数据配置与 Editor 工具 |

---

## 玩法

- **12 个卡位**分别对应点数 1–12。每回合掷两枚 d6，玩家需要做一个关键选择：
  - **分开**：两颗骰子分别触发各自点数对应的两个卡位；
  - **合成**：两颗骰子点数相加，只触发和数对应的一个卡位。
- 卡位中的**主动卡**在自己回合触发；**被动卡**在敌方回合根据敌方骰子触发。原桌游中“在别人回合获得收益”的机制，在这里被改成“在 Boss 回合触发自己的被动组合”。
- 商店按稀有度分为**好贵的 / 还行的 / 便宜的**三档，可花金币刷新；每回合默认只能购买 1 张卡。
- 资源与词条：金币、生命、利息、重投、暴击率/暴击倍率、充能、无敌盾、穿刺、伤害翻倍、召唤小兵等。
- 三个职业：
  - **赌狗**：高暴击率与暴击伤害；
  - **黄牛**：每回合造成的伤害递增；
  - **酒鬼**：蓄能完成后下一次伤害增加。
- 敌方是 Boss + 小兵：Boss 会治疗、抽卡、召唤、升级小兵，也会直接对玩家造成伤害。

### 一回合的流程

1. 回合提示动画 → 玩家掷骰；
2. 选择“分开”或“合成”；
3. 按点数顺序触发玩家主动卡（逐张播放抖动/结算动画）；
4. 进入商店，购买/刷新卡牌，结束回合；
5. 敌方回合：Boss 掷骰 → 触发 Boss 技能；
6. 玩家选择如何结算敌方骰子 → 触发自己的被动卡；
7. 回到玩家回合。

---

## 技术亮点

### 1. 状态机驱动的回合流程

`GameFramework` 持有当前 `GameState`，`ChangeState()` 把新状态放入队列，在 `Update()` 中统一执行 `OnEnd → OnBegin`。这样在事件回调/协程里切换状态时，不会立刻销毁正在执行的 UI 或 MonoBehaviour，避免了一类常见的“回调中切场景”问题。

12 个状态分别负责登录、选职业、战斗开始、双方回合、掷骰、选骰、触发结算、商店、退出等职责。

```mermaid
stateDiagram-v2
    [*] --> Login
    Login --> PlayerChooseProfession : EventEnterGame
    Login --> QuitGame : EventQuitGame
    PlayerChooseProfession --> FightBegin : 选择职业
    FightBegin --> PlayerTurnBegin
    PlayerTurnBegin --> PlayerDice : 回合提示动画结束
    PlayerDice --> PlayerDice : 重投
    PlayerDice --> PlayerTrigger : 确认骰子
    PlayerTrigger --> PlayerBuyCard : isPlayerTurn == true
    PlayerBuyCard --> EnemyTurnBegin : 购买结束
    EnemyTurnBegin --> EnemyDice : 回合提示动画结束
    EnemyDice --> EnemyTrigger
    EnemyTrigger --> PlayerSelectEnemyDice : 敌方技能动画结束
    PlayerSelectEnemyDice --> PlayerTrigger : 确认敌方骰
    PlayerTrigger --> PlayerTurnBegin : isPlayerTurn == false
    QuitGame --> [*]
```

### 2. 类型安全的事件总线

`EventListener` 用 `Dictionary<Type, object>` 保存 `Action<T>`，状态和 UI 通过 `DispatchEvent<T>()` 收发结构体事件（如 `EventPlayerDiceResult`、`EventAnimationFinish`）。`GameFramework` 只向当前状态和**正在显示的 UI** 广播，减少无效回调。

### 3. 缓存式 UI 框架

`UIBase` 统一了 `OnCreate / OnShow / OnHide / OnClose` 生命周期；`GetUI<T>("Login")` 按名字从 `Resources/UI` 加载并缓存预制体，重复打开不会重复实例化。UI 只负责显示与转发事件，业务状态由 `FightManager` 和 `GameState` 维护。

### 4. 数据驱动的卡牌 / 敌人 / 职业

三份 JSON 配置放在 `Assets/Resources`：

- `CardDB.json`：卡位、价格、稀有度、主动/被动能力；
- `EnemyDB.json`：Boss 血量与 12 个卡位的技能组；
- `ProfessionDB.json`：职业初始属性。

`AbilityDB` 用 `type + param0 + param1 + charge` 描述一个效果；`AbilityMap` 在启动时把字符串映射到 33 个 `IAbility` 实现：

```csharp
abilityMap["money"] = new AbilityGetMoney();
abilityMap["attack"] = new AbilityAttack();
abilityMap["arrow"] = new AbilityArrow();
// ...
```

新增一个效果只需要：实现 `IAbility` → 在 `AbilityMap.BuildMap()` 注册 → 在 JSON 里填对应 `type`。另外还写了 Editor 菜单工具（`DB工具/导出 卡牌Json 模板文件` 等），可以从代码生成配置模板，降低手工填表出错率。

### 5. 表现层

- DOTween：卡牌触发抖动、回合提示淡入淡出；
- 协程：骰子滚动动画、按 1.0s / 0.5s 的节拍逐张结算卡牌；
- 动画结束事件（`EventAnimationFinish`）把“表现”与“状态推进”解耦。

### 6. 架构总览

```mermaid
flowchart TD
    Game["DiceHeroGame"] --> Framework["GameFramework"]
    Framework --> State["GameState 状态机"]
    Framework --> UI["UIBase + UI 缓存"]
    Framework --> Event["EventListener 事件总线"]
    State --> FightMgr["FightManager 单例"]
    State --> DBMgr["DBManager 单例"]
    FightMgr --> Model["Fight / Player / Enemy / Shop"]
    DBMgr --> JSON[("CardDB / EnemyDB / ProfessionDB")]
    Model --> Abilities["33 × IAbility"]
    JSON --> Abilities
    UI <--> Event
    State <--> Event
```

---

## 目录结构

```text
Assets/
├── Scripts/
│   ├── Framework/          # GameFramework、GameState、UIBase、EventListener、Singleton
│   ├── GameStates/         # 12 个回合状态
│   ├── UI/                 # UGUI 视图与交互（战斗、商店、骰子、选职业…）
│   ├── Editor/             # JSON 配置模板导出工具
│   ├── Ability.cs          # IAbility + 33 种能力实现 + AbilityMap
│   ├── Fight.cs            # Player / Enemy / Card / Shop / Dice 数据模型
│   ├── DBManager.cs        # JSON 配置加载与描述生成
│   ├── FightManager.cs     # 战斗生命周期、商店、买卡
│   ├── CardTypes.cs        # 卡牌 DB 结构
│   ├── EnemyTypes.cs       # 敌人 DB 结构
│   ├── ProfessionTypes.cs  # 职业 DB 结构
│   └── EventTypes.cs       # 事件结构体
├── Resources/
│   ├── UI/                 # UI 预制体
│   ├── Image/              # 卡牌 / 骰子 / 头像
│   ├── CardDB.json
│   ├── EnemyDB.json
│   └── ProfessionDB.json
├── Prefabs/                # 卡牌、骰子、怪物等预制体
├── Assets/                 # UI PSD/PNG 源文件（美术工作目录）
└── DiceHero.unity          # 主场景
```

> `Assets/Assets` 是美术源文件的导入目录，命名沿用 Jam 时的结构；`Assets/Modular Cards DEMO` 是未在主游戏中使用的付费素材包，已在 `.gitignore` 中排除。

---

## 如何运行

### 直接下载（Windows）

[**下载 Windows x64 构建**](https://github.com/chenglyes/DiceHero/releases/tag/v0.1.0-jam) —— 解压后运行 `Gj-DiceHero.exe`。Jam 原型，可能包含占位内容。

### 用 Unity 打开

1. 安装 **Unity 2022.3.62f3c1**（或任意 2022.3 LTS 版本）；
2. Unity Hub → *Add project from disk* → 选择本仓库根目录；
3. 打开 `Assets/DiceHero.unity`；
4. 点击 Play。

DOTween 已随项目放在 `Assets/Plugins/Demigiant/DOTween`，不需要额外安装。首次打开时 Unity 可能会提示升级 API，接受即可。

### 构建

`Build/` 目录未提交到仓库。可在 Unity 中 *File → Build Settings* 选择 Windows / WebGL 自行构建。

---

## 操作说明

| 操作 | 方式 |
| --- | --- |
| 掷骰 / 打开骰子面板 | 点击左侧 `ROLL` 按钮 |
| 重投 | 骰子面板中的“重投”按钮，消耗重投次数 |
| 分开 / 合成 | 骰子面板底部的“呐，分开” / “呐，合成” |
| 打开商店 | 购买阶段自动弹出；也可点击 `SHOP` 再次打开 |
| 刷新商店 | 每档右侧 `Refresh`，消耗 5 金币 |
| 购买卡牌 | 点击商店中的卡牌 |

---

## 扩展内容

卡牌配置示例：

```json
{
  "id": 101,
  "seat": 1,
  "price": 5,
  "rarity": 0,
  "type": 0,
  "name": "Coin",
  "activeAbilities": [
    { "type": "money", "param0": 1, "param1": 0, "charge": 0 }
  ],
  "passiveAbilities": [
    { "type": "attack", "param0": 1, "param1": 0, "charge": 0 }
  ]
}
```

- `seat`：卡牌可以放入的卡位（1–12）；
- `rarity`：商店分档（0 便宜 / 1 还行 / 2 好贵）；
- `type`：0 商店卡、1 初始套牌、2 Boss 奖励（预留）；
- `activeAbilities` / `passiveAbilities`：主动 / 被动效果列表。

---

## 已知限制 / Roadmap

这是一个 Game Jam 原型，核心循环可玩，但不是完整商业项目：

- 胜负判定、结算界面、存档、设置、音效尚未完成；
- 132 条卡牌配置中包含占位/测试数据，部分能力（如 `obtainlevel`、`move_soldier`）仍是 TODO；JSON 中可能存在未注册的 `type`，触发对应卡牌时会空引用；
- 数值、美术、UI 布局均为占位；标题页的“我美术呢？”是 Jam 自嘲；
- 战斗结算存在一些边界情况，暂无自动化测试；
- 第三方素材授权见 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。

后续计划：

- [ ] 补齐胜负判定与结算流程；
- [ ] 清理占位卡牌与未注册 `Ability`，加载时做配置校验；
- [ ] 为伤害/商店/能力结算补 EditMode 单元测试；
- [ ] 把 `Resources.Load` 迁移到 Addressables；
- [ ] 加入音效、对象池与 WebGL 构建；
- [ ] 继续打磨数值与美术。

---

## 许可与致谢

- **代码**：MIT，见 [LICENSE](LICENSE)；
- **美术 / 第三方插件**：不在 MIT 范围内，见 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)；
- **灵感来源**：桌游 **Space Base**（John D. Clair / AEG）的 12 卡位双骰机制。本项目是非商业 Jam 原型，与原作者及出版社无关联；
- **工具**：DOTween（Demigiant）；
- **感谢**：一起参加 Game Jam 的队友，以及所有试玩并给出反馈的同事。

---

## 联系

- GitHub：[@chenglyes](https://github.com/chenglyes)
- 如果这个项目对你有帮助，欢迎 Star ⭐
