<p align="right"><a href="transparent-window.md"><img src="../assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../../README.zh.md) › [📘 文档](../README.zh.md) › [⚙️ 功能详解](README.zh.md) › 🪟 透明窗口</sub>

# 🪟 透明窗口

## 👀 它做什么

你只看得到角色本人。没有标题栏，没有边框，也没有背景。她周围是什么，你看到的就是什么：桌面、浏览器、视频。

<img src="../assets/window.zh.svg" alt="四步：普通窗口，去掉边框，背景透明，点身体以外的地方会点到后面的程序" width="100%">

这一页讲的是图里的第 2 步和第 3 步。第 4 步在[鼠标和拖动](mouse-and-dragging.zh.md)那一页。

## 🧠 原理

### 先知道三件事

- **窗口**是屏幕上属于某一个程序的一块长方形。Windows 通常会在它外面画一圈边框。
- **像素**是画面上的一个点。它存着四个数：红、绿、蓝，还有 **alpha**。alpha 表示这个点有多“实”，0 是完全透明，1 是完全不透明。
- 每个程序只负责画自己窗口里的画面。Windows 里有一个叫**桌面窗口管理器**（DWM）的部分，它把所有窗口的画面叠在一起，变成你在屏幕上看到的样子。

所以思路说起来很简单：交给 DWM 一张只有角色是“实”的画面，并且请它照这个来叠。

### 一个像素的旅程

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    wipe["相机先把画面清空<br>每个像素 alpha 都是 0"] --> draw["画上角色<br>她身上的像素 alpha 是 1"]
    draw --> avg["着色器取平均<br>边缘的像素落在 0 和 1 之间"]
    avg --> hand["Unity 把画面交给 Windows<br>alpha 也一起交出去"]
    hand --> dwm["DWM 把它和<br>后面的内容叠在一起"]
    dwm --> screen["屏幕"]
```

对每一个像素，DWM 都这样算：**看到的颜色 = 我们的颜色 +（1 − alpha）× 后面的颜色**。

| 像素 | alpha | 你看到的 |
| --- | :-: | --- |
| 她旁边的空白 | 0 | 只有后面的内容 |
| 她外套的中间 | 1 | 只有她 |
| 她头发的边缘 | 大约 0.5 | 一半是她，一半是后面的内容 |

### 七个开关，必须全部设对

| | 开关 | 大白话 | 在哪里设置 |
| :-: | --- | --- | --- |
| 1 | 窗口样式 `WS_POPUP` | 一种没有标题栏和边框的窗口 | `NativeWindow.MakeTransparent` |
| 2 | 窗口样式 `WS_EX_LAYERED` | 把窗口标记成一个“图层”，可以透明，也可以让鼠标穿过 | `NativeWindow.MakeTransparent` |
| 3 | `DwmExtendFrameIntoClientArea`，边距设为 −1 | 告诉 DWM：整个窗口都按画面自带的 alpha 来叠 | `NativeWindow.MakeTransparent` |
| 4 | 相机背景的 alpha 设为 0 | 空白的地方一开始就是“什么都没有” | `DesktopCompanion.SetUpPicture` |
| 5 | 打开“保留帧缓冲的 alpha” | 让 Unity 在画好的画面里保留 alpha | `DesktopBuilder.ApplyPlayerSettings` |
| 6 | 关闭“flip model 交换链” | 见下面的说明 | `DesktopBuilder.ApplyPlayerSettings` |
| 7 | 关闭后期处理和它自带的边缘平滑 | 见下面的说明 | `DesktopCompanion.SetUpPicture` |

**第 6 个开关**：程序交给 Windows 的不是单独一张画面，而是轮流使用的一小组画面，叫**交换链**：一张正在显示时，下一张正在画，画好了就交换。“flip model”是一种更新、更快的交换方式，但对我们这种窗口，它不理会 alpha，所以用回旧的方式。

**第 7 个开关**：**后期处理**是指角色画完之后，再对整张画面加的效果，比如边缘平滑。在这个项目用的 Unity 画图系统版本里，这些效果不会保留 alpha。边缘改用[另一种办法](smooth-edges.zh.md)来平滑。

alpha 在半路丢掉的话，窗口就会变成一个实心的长方形：

<img src="../assets/compare-alpha.png" alt="左：一个黑色的长方形，角色在里面，后面是像桌面一样的背景。右：只有角色，她周围能看到背景" width="80%">

<sub>左：为了拍这张图，特意把第 7 个开关重新打开。右：七个开关全部设对。</sub>

### 启动时不闪一下

有一个叫 `PrepareWindow` 的函数，会在 Unity 的启动标志出现之前运行。它去掉边框，并把窗口移到角色将要站的那个角落，所以不会闪出一个普通窗口。

## ⚠️ 限制

- 只能在 Windows 上用，因为用到的都是 Windows 自己的函数。
- 只在打包后的程序里有效。在 Unity 编辑器里这段代码什么都不做，角色会站在一片纯色前面。
- 启动时会显示几秒“Made with Unity”标志。免费的 Unity 许可证不允许去掉它。
- 透明窗口是桌面角色软件的常见做法，不是这个项目发明的。

## 📂 代码在哪

| 文件 | 函数 | 做什么 |
| --- | --- | --- |
| [`NativeWindow.cs`](../../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) | `FindPlayer` | 找到程序自己的窗口 |
| | `MakeTransparent` | 第 1 到 3 个开关 |
| [`DesktopCompanion.cs`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | `PrepareWindow` | 在启动标志出现前去掉边框 |
| | `SetUpPicture` | 第 4 和第 7 个开关 |
| [`DesktopBuilder.cs`](../../unity/Assets/Tsukumo/Editor/DesktopBuilder.cs) | `ApplyPlayerSettings` | 第 5 和第 6 个开关 |
