<p align="right"><a href="how-it-works.md"><img src="assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../README.zh.md) › [📘 文档](README.zh.md) › 🪟 透明窗口的原理</sub>

# 🪟 透明窗口的原理

角色其实还在一个普通的 Windows 窗口里。程序去掉了边框，让空白处变透明，并且让鼠标能穿过空白处。

<img src="assets/window.zh.svg" alt="四步：普通窗口，去掉边框，背景透明，点身体以外的地方会点到后面的程序" width="100%">

## 👣 六个步骤

| | 步骤 | 怎么做 | 技术名称 |
| :-: | --- | --- | --- |
| 1 | 去掉边框 | 把窗口改成没有标题栏和边框的样式 | `SetWindowLongPtr`、`WS_POPUP` |
| 2 | 背景透明 | 每个像素都有一个"不透明度"，叫 alpha。背景设为 0，身体设为 1，由 Windows 把窗口和后面的内容叠在一起 | `DwmExtendFrameIntoClientArea` |
| 3 | 始终在最上层 | 把窗口标记为置顶，标记丢了就补上 | `HWND_TOPMOST` |
| 4 | 鼠标在不在身上 | 把画面缩小成一张只有 alpha 的剪影，查鼠标那一点。两腿之间的空隙也算空白 | `AsyncGPUReadback` |
| 5 | 点击穿透 | 鼠标不在身上时打开窗口的"忽略鼠标"开关，移到身上再关掉 | `WS_EX_TRANSPARENT` |
| 6 | 拖动 | 按下时记住鼠标和窗口的距离，松手前一直保持这个距离 | `GetCursorPos`、`SetWindowPos` |

第 4 步不会让程序停下来等。剪影会晚一点才从显卡传回来，所以判断时用的画面可能稍微旧一点。

## 🧗 难在哪里

- 👻 **透明信息会丢**：Unity 默认的窗口显示方式（flip-model 交换链）和渲染管线的后期处理（包括抗锯齿）都会丢掉 alpha，所以都关掉了。
- 🪜 **边缘有锯齿**：没有抗锯齿，轮廓会很粗糙，所以把画面的宽和高都放大到三倍来画，再缩小取平均。
- ⚪ **边缘发白或发黑**：半透明边缘的颜色要先乘以 alpha，再交给 Windows 叠加（预乘 alpha）。
- 🖥️ **两块屏幕缩放不同**：窗口移到另一块屏幕时，Windows 会改变它的大小。程序每一帧都会对比，发现不一样就改回来。

## 📂 代码在哪

在 [`unity/Assets/Tsukumo/`](../unity/Assets/Tsukumo) 里：

| 文件 | 作用 |
| --- | --- |
| [`Desktop/DesktopCompanion.cs`](../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | 主要行为：大小、位置、剪影、拖动。建议从靠近结尾的 `Update()` 读起 |
| [`Desktop/NativeWindow.cs`](../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) | 所有和 Windows 打交道的调用 |
| [`Desktop/Shaders/DesktopPresent.shader`](../unity/Assets/Tsukumo/Desktop/Shaders/DesktopPresent.shader) | 缩小大图取平均、修正边缘颜色、生成剪影 |
| [`Characters/CharacterLoader.cs`](../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | 读取角色文件夹，并让相机对准角色 |
| [`Editor/DesktopBuilder.cs`](../unity/Assets/Tsukumo/Editor/DesktopBuilder.cs) | 打包成 Windows 程序的菜单 |

透明窗口是桌面角色软件的常见做法，不是这个项目发明的。
