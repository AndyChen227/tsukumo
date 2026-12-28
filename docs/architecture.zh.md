<p align="right"><a href="architecture.md"><img src="assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../README.zh.md) › [📘 文档](README.zh.md) › 🧩 2 · 整体结构</sub>

# 🧩 2 · 整体结构

程序由哪几块组成，每一块负责什么，它们之间怎么交接。

**一句话概括**：一个小小的读取器读入角色文件夹，Unity 把角色画出来，我们的窗口代码请 Windows 只显示她本人，不要边框，也不要背景。

## 👷 三个干活的

这个程序像一个三人小组。大部分工作由现成的软件完成，我们自己写的代码只是中间那一小块，负责让它们配合起来。

| 谁 | 它是什么 | 在这里负责什么 |
| --- | --- | --- |
| 🎮 **Unity** | 用来做 3D 程序和游戏的现成工具，也叫“引擎” | 每秒把 3D 角色画很多次，读取模型文件，并把项目变成可以双击打开的程序 |
| 🧵 **我们自己的代码** | 15 个文件，共 2134 行，用 C# 语言写 | 选择并读取角色，让她动起来、脸上有表情，把窗口变成透明的，决定鼠标做什么 |
| 🪟 **Windows** | 操作系统 | 管理窗口，把它和后面的内容叠在一起，并告诉我们鼠标在哪里 |

## 🗺️ 各部分的关系图

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TB
    folder[("📁 characters/sample-a/<br>character.json + model.vrm")]
    subgraph scene["🎬 Unity 里叫 Main 的场景"]
        cam["相机"]
        loader["CharacterLoader<br>读取角色"]
        companion["DesktopCompanion<br>管理桌面窗口"]
        menu["CharacterMenu<br>右键菜单"]
        character["Character<br>动作和表情"]
        cam --- loader
        cam --- companion
    end
    subgraph helpers["🧰 帮手"]
        univrm["UniVRM<br>别人做的<br>读取 .vrm 文件"]
        body["CharacterBones<br>Movements<br>Emotions<br>LooseBones<br>VrmFace"]
        shader["DesktopPresent<br>着色器<br>完成最后的画面"]
        native["NativeWindow<br>NativeMenu<br>和 Windows 打交道"]
    end
    subgraph win["🪟 Windows"]
        dwm["桌面窗口管理器<br>把所有窗口叠在一起"]
        screen["屏幕"]
    end
    folder --> loader
    loader --> univrm
    loader --> character
    character --> body
    companion --> menu
    menu --> character
    companion --> shader
    companion --> native
    menu --> native
    native --> dwm
    dwm --> screen
```

图里的几个词：

- **场景**是 Unity 的说法，可以理解成一个“房间”和里面所有的东西。我们的场景里有一台相机和一盏灯，角色是程序启动时才放进去的。
- **相机**决定画面里拍到什么，和真的相机一样。
- **组件**是挂在场景里某个东西上的一段行为。`CharacterLoader`、`DesktopCompanion` 和 `CharacterMenu` 是挂在相机上的三个组件。`Character` 也是组件，角色读进来时才挂到她身上：图里从 `CharacterLoader` 指向它的箭头就是这个意思。
- **着色器**是在显卡上运行的小程序，决定每个像素是什么颜色。
- 帮手里的 `CharacterBones` 负责摆骨骼，`Movements` 是她会的日常动作，`Emotions` 是带情绪的动作，`LooseBones` 负责头发和裙摆，`VrmFace` 负责脸。

## 🎞️ 一帧里发生了什么

一**帧**就是一张画好的画面，程序每秒画 60 帧。每一帧开始时，`Character` 先算出她这一刻的姿势和脸，见[动作](features/movements.zh.md)。然后画面走两条路：一条通向屏幕，另一条小一点，用来告诉程序她的身体在哪里。

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    pose["算出这一帧的<br>姿势和表情"] --> model["3D 角色<br>和灯光"]
    model --> big["大图<br>宽和高都是 3 倍<br>有颜色和 alpha"]
    big --> avg["着色器把 3 x 3 个<br>像素平均成一个"]
    avg --> winpic["窗口画面"]
    winpic --> dwm["Windows 把它和<br>后面的内容叠在一起"]
    dwm --> scr["屏幕"]
    big --> mask["小剪影<br>只有 alpha"]
    mask -. "稍后才传回来" .-> mem["内存"]
    mem --> hit{"鼠标在<br>身体上吗"}
    hit -- "在" --> catch["窗口接住鼠标"]
    hit -- "不在" --> pass["点击落到<br>后面的程序上"]
```

**alpha** 是每个像素除了红、绿、蓝之外的第四个数，表示这个像素有多“实”：0 是完全透明，1 是完全不透明。这个项目里几乎所有的技巧，都是为了让 alpha 一路正确地传到屏幕上。

在我的 2560 × 1440 屏幕上，窗口画面是 238 × 476 像素，大图是 714 × 1428，剪影是 119 × 238。

## 🚀 程序启动时发生了什么

```mermaid
sequenceDiagram
    actor You as 你
    participant App as 程序
    participant DC as DesktopCompanion
    participant CL as CharacterLoader
    participant Win as Windows
    You->>App: 双击
    App->>Win: 打开普通窗口
    DC->>Win: 去掉边框
    Note over App: 启动标志，载入场景
    CL->>CL: 读 character.json
    CL->>App: 载入模型，让她活起来
    DC->>Win: 大小、透明、置顶
    App-->>DC: 第一张剪影
    DC->>Win: 站到任务栏上
    loop 每一帧
        DC->>Win: 鼠标在哪
        DC->>Win: 接住或放过点击
        App->>App: 她的姿势和表情
    end
```

用文字再说一遍：

1. 你双击 `Tsukumo.exe`，Unity 打开一个普通窗口。
2. 在启动标志出现之前，`DesktopCompanion` 去掉边框，并把窗口移到她将要站的那个角落。
3. 场景载入。`CharacterLoader` 读取 `character.json`，载入 `model.vrm`，让相机对准她，放下她的手臂，并给她装上 `Character`。从这一刻起她开始呼吸和眨眼。
4. `DesktopCompanion` 设定窗口大小，让它变透明，并保持置顶。
5. 第一张剪影传回来之后，它移动窗口，让她的脚正好踩在任务栏上。
6. 从这以后的每一帧，它都会询问鼠标在哪、按键有没有按下，然后决定让窗口接住鼠标还是放过去，在拖动时让窗口跟着走，在她身上点右键时打开菜单。

## 📂 文件

我们自己的代码都在 [`unity/Assets/Tsukumo/`](../unity/Assets/Tsukumo) 里。

| 文件 | 行数 | 作用 | 在哪一页讲 |
| --- | :-: | --- | --- |
| [`Characters/CharacterLoader.cs`](../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | 84 | 读取角色文件夹，载入模型，让相机对准她，让她活起来 | [读取角色](features/character-loading.zh.md) |
| [`Characters/Character.cs`](../unity/Assets/Tsukumo/Characters/Character.cs) | 228 | 程序其他部分眼里的角色：让她做一个动作。呼吸、眨眼、换重心和自己找事做由它自己来 | [动作](features/movements.zh.md)、[表情](features/expressions.zh.md) |
| [`Characters/CharacterBones.cs`](../unity/Assets/Tsukumo/Characters/CharacterBones.cs) | 411 | 用同一种方式给任何人形模型摆姿势：骨头按角度转，脚踩稳、膝盖自己弯，手可以放到指定的地方 | [动作](features/movements.zh.md) |
| [`Characters/Movement.cs`](../unity/Assets/Tsukumo/Characters/Movement.cs) | 80 | 所有动作（`Movement`）和所有站法（`Posture`）的共同样子。动作包括身体和脸 | [动作](features/movements.zh.md) |
| [`Characters/Movements.cs`](../unity/Assets/Tsukumo/Characters/Movements.cs) | 345 | 十一个日常动作，和平时的站法 | [动作](features/movements.zh.md) |
| [`Characters/Emotions.cs`](../unity/Assets/Tsukumo/Characters/Emotions.cs) | 237 | 六个带情绪的动作：开心、生气、难过、惊讶、放松、眨单眼 | [表情](features/expressions.zh.md) |
| [`Characters/Poses.cs`](../unity/Assets/Tsukumo/Characters/Poses.cs) | 40 | 好几个动作共用的手的摆法，比如叉腰、背手、挡在嘴前 | [动作](features/movements.zh.md) |
| [`Characters/LooseBones.cs`](../unity/Assets/Tsukumo/Characters/LooseBones.cs) | 56 | 让头发和裙摆跟着身体晃 | [动作](features/movements.zh.md) |
| [`Characters/IFace.cs`](../unity/Assets/Tsukumo/Characters/IFace.cs) | 26 | 脸的接口，和约定好的表情名字 | [表情](features/expressions.zh.md) |
| [`Characters/VrmFace.cs`](../unity/Assets/Tsukumo/Characters/VrmFace.cs) | 38 | VRM 模型的脸 | [表情](features/expressions.zh.md) |
| [`Desktop/DesktopCompanion.cs`](../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | 216 | 总指挥：大小、位置、两张画面、鼠标 | [鼠标和拖动](features/mouse-and-dragging.zh.md)、[她站在哪里](features/position-and-screens.zh.md) |
| [`Desktop/NativeWindow.cs`](../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) | 138 | 窗口和鼠标方面向 Windows 提的所有请求 | [透明窗口](features/transparent-window.zh.md) |
| [`Desktop/CharacterMenu.cs`](../unity/Assets/Tsukumo/Desktop/CharacterMenu.cs) | 54 | 决定右键菜单里有什么 | [右键菜单](features/right-click-menu.zh.md) |
| [`Desktop/NativeMenu.cs`](../unity/Assets/Tsukumo/Desktop/NativeMenu.cs) | 103 | 显示一个 Windows 的菜单，不让她卡住 | [右键菜单](features/right-click-menu.zh.md) |
| [`Desktop/Shaders/DesktopPresent.shader`](../unity/Assets/Tsukumo/Desktop/Shaders/DesktopPresent.shader) | 67 | 把大图取平均，处理边缘的颜色，生成剪影 | [平滑的边缘](features/smooth-edges.zh.md) |
| [`Editor/DesktopBuilder.cs`](../unity/Assets/Tsukumo/Editor/DesktopBuilder.cs) | 78 | 把项目打包成程序的菜单。它只在 Unity 里运行，不会进入打包好的程序 | [打包成程序](features/building-the-app.zh.md) |

另外有两样别人做的东西是直接拿来用的：[UniVRM](https://github.com/vrm-c/UniVRM) 负责读取 `.vrm` 角色文件，Unity 的通用渲染管线（URP）负责画图。

## 🔌 可以往上加东西的地方

这个项目是开源的，所以代码里特意留了几个**接口**：约定好的接入点。想加东西的人只需要写自己的那一小块，不用改别的地方。

| 想加什么 | 要写什么 | 怎么接上 | 说明 |
| --- | --- | --- | --- |
| 一个新动作，比如耸肩 | 一个 `Movement` | `character.AddMovement("shrug", ...)` | [动作](features/movements.zh.md#-加一个自己的动作) |
| 动作里的脸 | `Movement` 里的 `Face` | 写在动作里，不用另外接 | [表情](features/expressions.zh.md#-给动作配一张脸) |
| 两个动作之间的另一种站法 | 一个 `Posture` | `character.Stance = ...` | [动作](features/movements.zh.md#-换一种站法) |
| 另一种做表情的模型 | 一个 `IFace` | 读入模型时交给 `Character` | [表情](features/expressions.zh.md#-支持另一种脸) |
| 一个菜单项 | `CharacterMenu` 里的一行 | 写上文字和要做的事 | [右键菜单](features/right-click-menu.zh.md#-加一个菜单项) |
| 让她对某件事做出反应 | 不用写新的类 | `character.Play("happy")`、`character.Play("wave")` | [动作](features/movements.zh.md) |

最后一行是让她做动作的那一句话，带情绪的动作和日常动作用的是同一句。现在用它的只有右键菜单。以后的功能不会自己说这一句，而是把请求单交给**核心**，由核心排好队，再替它们说。见下面的[分三层，谁可以叫谁](#-分三层谁可以叫谁)。

## 🔒 哪些公开，哪些只留在本地

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    subgraph pub["🌍 在 GitHub 上"]
        code["程序代码"]
        samples["两个示例角色"]
        docs["这些文档"]
    end
    subgraph priv["🔒 只在我的电脑里"]
        mine["我自己的角色<br>和她的渲染方式"]
        builds["打包好的程序"]
        keys["密钥和密码"]
    end
    code -. "没有它也必须能运行" .-> mine
```

[`.gitignore`](../.gitignore) 是一份“git 不要碰这些文件”的名单。里面有两条规则把两边分开：

- 在 Unity 项目里，所有私人内容都放在一个被忽略的文件夹 `Assets/_Local/` 里。公开的代码从不引用它，所以没有它项目也能打开。
- 在 `characters/` 里，除了两个示例角色，其他文件夹全部被忽略。这样不能分享的模型就不会被误传上去。

## 🧱 分三层，谁可以叫谁

上面讲的都是现在已有的部分，也就是她本人。以后要加的聊天、提醒和其他功能，不会和她直接连在一起，中间隔着一个**核心**。这是整个程序的骨架，写任何新功能之前，都要先看这张图。

> 🚧 第二层和第三层是计划，程序里还没有。✅ 现在已有 · 📌 已经决定，还没做

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    subgraph top["🧰 第三层 · 功能：决定要做什么 📌"]
        chat["💬 打字聊天"]
        idle["🗣️ 主动开口"]
        skill["⏰ 提醒、作业清单<br>和别的技能"]
        hw["🥤 硬件发来的消息"]
        chat ~~~ skill
        idle ~~~ hw
    end
    core["👻 第二层 · 核心 📌<br>收请求单，排队<br>换成她的语气"]
    subgraph body["🧍 第一层 · 她本人"]
        ch["Character ✅<br>动作和表情"]
        win["DesktopCompanion ✅<br>桌面窗口和鼠标"]
        bubble["💬 文字气泡 📌"]
    end
    top -- "📝 只交请求单" --> core
    core -. "📣 告诉它们发生了什么" .-> top
    core -- "character.Play(...)" --> ch
    core -- "要说的话" --> bubble
    classDef planned stroke-dasharray: 5 4
    classDef done fill:#d3f9d8,stroke:#2f9e44,color:#1b1b1b
    class chat,idle,skill,hw,core,bubble planned
    class ch,win done
```

| 谁 | 可以 | 不可以 |
| --- | --- | --- |
| 🧰 功能 | 把请求单交给核心<br>用核心提供的定时和记事本 | 自己去碰文字气泡或 `Character`<br>翻别的功能的记事本<br>认屏幕上是哪个角色 |
| 👻 核心 | 用 `character.Play(...)` 让她做动作<br>让气泡显示她要说的话 | 知道某一个具体的功能<br>比如什么是吃药、什么是记账 |
| 🧍 她本人 | 自己呼吸、眨眼、找事做<br>被叫到时做一个动作 | 知道核心、功能或 AI 的存在 |

这样分的好处是：加一个新功能时，核心和她本人的代码都不用改；换一个角色时，所有功能照常能用。

**现在的情况**：程序里只有第一层。眼下会叫她做动作的只有右键菜单，它直接用 `character.Play`。核心做出来以后，右键菜单也走同一个入口。

核心不会一次做完，而是跟着功能一点点长出来：做打字聊天时先有入口，做主动开口时再有排队。排队的规矩和东西存在哪，见[核心怎么工作](platform/core.zh.md)。每一步具体做什么，见项目规划里的[步骤卡](plan.zh.md#-步骤卡)。

角色文件夹只管形象、性格和台词，和功能完全分开。以后别人怎么加功能、加角色、接硬件，见[平台构想](platform/README.zh.md)。
