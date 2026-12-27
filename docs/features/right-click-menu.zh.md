<p align="right"><a href="right-click-menu.md"><img src="../assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../../README.zh.md) › [📘 文档](../README.zh.md) › [⚙️ 功能详解](README.zh.md) › 📋 右键菜单</sub>

# 📋 右键菜单

## 👀 它做什么

在她身上点鼠标右键，会弹出一个菜单。它是**一个列表**，里面是她现在会做的所有事：

- **每一项都是一个动作**，现在是十七个：招手、点头、打哈欠这样的日常动作，和开心、生气、难过这样带着情绪的动作。点哪个，她就马上把它从头到尾做一遍，脸和身体一起，做完回到平时的样子。
- **退出**在最下面，用来关掉程序。在这之前，只能去任务管理器里关。

<img src="../assets/menu.zh.svg" alt="示意图：小精灵站在任务栏上，鼠标在她身上点右键，旁边弹出一个列表：招手、点头、鞠躬等等，接着是开心、生气、难过等等，一条线下面是退出。列表旁边的说明：每一项都是一个动作，点哪个她就从头到尾做一遍，做完回到平时的样子" width="100%">

<sub>示意图，不是截图，十七个动作里只画了六个。菜单本身是 Windows 的普通菜单，样子跟你系统里其他菜单一样。</sub>

在中文的 Windows 上菜单是中文的，在其他语言的 Windows 上是英文的。点菜单以外的任何地方，菜单就会关掉。

点她身体旁边的空白处不会弹出菜单，那一下右键会落到后面的程序上，和[左键](mouse-and-dragging.zh.md)一样。

## 🧠 原理

### 为什么用 Windows 自己的菜单

她的窗口只比她本人大一点。如果在窗口里面自己画一个菜单，菜单会放不下，超出窗口的部分会被切掉。

Windows 的菜单是一个独立的小窗口，可以出现在屏幕的任何位置。靠近屏幕边缘时它会自己换方向，在缩放不同的屏幕上也会自己调整大小。这些都不用我们操心。

### 菜单里的内容从哪来

菜单不是写死的。每次打开时，[`CharacterMenu`](../../unity/Assets/Tsukumo/Desktop/CharacterMenu.cs) 都去问角色一个问题：你会哪些[动作](movements.zh.md)？然后把答案一项一项排进列表。

所以以后给她加了新的动作，或者换了一个脸上[表情](expressions.zh.md)更多的模型，菜单会自己跟着变，不用改这个文件。

### 为什么是一个列表

这个菜单改过两次。

一开始它有“动作”和“表情”两项，各自展开一个子菜单：动作做一次就结束，表情选了之后会一直保持，前面打一个勾。后来两个子菜单合成了一个列表，中间用一条线隔开。

可是别扭的地方其实不在菜单上，而在“一直保持的表情”本身：先选了“生气”，再点“招手”，她就板着脸招手。所以现在没有能一直保持的表情了。开心、生气这些也是做一次就结束的动作，每个动作都带着和它相配的脸，见[表情](expressions.zh.md)。菜单里的东西于是只剩一种，不需要那条线，也不需要打勾。

### 她为什么不会卡住

Windows 显示菜单的那个函数有一个特点：它会一直等，等到你选了一项或者关掉菜单，才把控制权交回来。

程序里按顺序干活的一个“工人”，叫做一条**线程**（thread）。画她的那条线程叫主线程。如果让主线程去显示菜单，它就会停在那里等，菜单开着的这段时间里没有人画她，她会像被冻住一样。

所以菜单由另一条线程来显示：

```mermaid
%%{init: {"sequence": {"mirrorActors": false}}}%%
sequenceDiagram
    actor You as 你
    participant Main as 主线程
    participant Menu as 菜单线程
    participant Win as Windows
    You->>Main: 在她身上按下右键
    Main->>Main: 问角色会什么
    Main->>Menu: 显示这个菜单
    Menu->>Win: 打开菜单，然后等
    Note over Main: 她照常呼吸、眨眼
    You->>Win: 点“招手”
    Win-->>Menu: 选了哪一项
    Menu-->>Main: 留下一张纸条
    Main->>Main: 下一帧：照纸条去做
```

最后两步是有讲究的：Unity 规定，只有主线程可以碰角色。所以菜单线程自己不动手，只留下一张“选了哪一项”的纸条。主线程每一帧看一眼有没有纸条，有就照着做。

### 怎么知道右键点在她身上

和左键用的是同一张[剪影](mouse-and-dragging.zh.md)。[`DesktopCompanion`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) 每一帧询问 Windows 右键是不是按着。在按下的那一刻，如果鼠标正在她身上，而且她的窗口在那一点是最前面的，它就发出一个通知，叫 `MenuRequested`。`CharacterMenu` 听到通知后去打开菜单。

如果在 Windows 设置里把鼠标左右键对调了，这里也会跟着对调。

## 🔌 加一个菜单项

新的动作不需要改菜单。要加别的东西，在 `CharacterMenu.cs` 的 `Open` 里加一行，写上显示的文字和选中后要做的事：

```csharp
menu.Add(Label("Hello"), () => Debug.Log("hello"));
```

想让它在中文 Windows 上显示中文，就在同一个文件上方的 `Chinese` 表里加一行 `["Hello"] = "打个招呼"`。

以后菜单变长了，也可以再用子菜单：另建一个 `NativeMenu`，用同样的办法往里加，再用 `menu.Add(Label("More"), other)` 把它挂上去。

## ⚠️ 限制

- 用过菜单之后，你原来在打字的那个窗口可能不再是当前窗口，要先点它一下。原因是菜单需要一个看不见的小窗口来“认领”它，打开菜单时这个小窗口会变成当前窗口。
- 只测试过用鼠标操作菜单，没有测试过键盘。
- 菜单文字只有中文和英文。自己加的动作，显示的是加进去时起的名字。模型自带的、约定名字之外的表情，显示的是模型里的名字。
- 同一时间只能开一个菜单。
- 动作多了，列表会变长。示例角色现在有十七个动作。

## 📂 代码在哪

| 文件 | 位置 | 做什么 |
| --- | --- | --- |
| [`DesktopCompanion.cs`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | `Update`、`MenuRequested` | 发现右键点在她身上，发出通知 |
| [`NativeWindow.cs`](../../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) | `SecondaryButtonDown` | 问 Windows 右键是不是按着 |
| [`CharacterMenu.cs`](../../unity/Assets/Tsukumo/Desktop/CharacterMenu.cs) | `Open` | 决定菜单里有什么 |
| | `Label` | 选中文还是英文 |
| [`NativeMenu.cs`](../../unity/Assets/Tsukumo/Desktop/NativeMenu.cs) | `Open`、`Run` | 在另一条线程上显示 Windows 的菜单 |
| | `RunChosen` | 回到主线程，做选中的那件事 |
