<p align="right"><a href="mouse-and-dragging.md"><img src="../assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../../README.zh.md) › [📘 文档](../README.zh.md) › [⚙️ 功能详解](README.zh.md) › 🖱️ 鼠标和拖动</sub>

# 🖱️ 鼠标和拖动

## 👀 它做什么

- 在她身上按住鼠标并移动：她会跟着鼠标走。
- 点她身体旁边的地方，哪怕离得很近：点击会落到她后面的程序上，就像她不在那里一样。

窗口其实还是一个长方形，只是长方形里空白的部分不接鼠标。

## 🧠 原理

### 一张用来查询的剪影

程序需要随时知道鼠标是不是在她身上。为此它保存着一张她的黑白小图，也就是**剪影**。程序员也把它叫做**遮罩**（mask）。

<img src="../assets/compare-silhouette.png" alt="左：程序窗口里的示例角色 A。右：同样的形状，黑底上的白色剪影" width="70%">

<sub>左：你看到的画面。右：程序查看的那张图，从运行中的程序里保存出来并放大。白色表示“身体”。左边缘那些浅色的形状是她身后测试背景的一部分。</sub>

剪影是用刚画好的那张画面做出来的，只保存 alpha，也就是每个像素“有多实”的数值。它的宽和高都是窗口的一半，在我的屏幕上是 119 × 238，对鼠标来说已经够精确。

这张图放在显卡的内存里，读取鼠标的那部分代码没法直接去那里看。所以程序会要一份拷贝。拷贝要过一小会儿才送到，程序不会停下来等它，而且同一时间只发出一个请求。

### 每一帧里发生的事

**帧**是动画里的一张画面，程序每秒画 60 帧。

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["问 Windows<br>鼠标在哪"] --> b{"在窗口<br>范围内吗"}
    b -- "不在" --> off["不在她身上"]
    b -- "在" --> c["在剪影里<br>查这一点"]
    c --> d{"数值达到<br>255 里的 40 吗"}
    d -- "没有" --> off
    d -- "达到" --> on["在她身上"]
    off --> t["窗口让鼠标<br>穿过去"]
    on --> s["窗口接住<br>鼠标"]
```

255 里的 40 大约是 16%。轮廓柔和边缘上那些很淡的像素不算身体。

“让鼠标穿过去”是每个窗口都有的一个开关，叫 `WS_EX_TRANSPARENT`。每当判断结果变了，程序就拨一下这个开关。

### 拖动

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    idle(["站着"]) -- "在她身上按下鼠标" --> drag(["被拖着"])
    drag -- "松开鼠标" --> idle
    drag -- "每一帧：窗口位置 =<br>鼠标位置 − 抓取点" --> drag
```

开始拖动时，程序会记下**抓取点**：从窗口的角到鼠标的距离。只要鼠标一直按着，就移动窗口，让这个距离保持不变。所以把她拿起来的时候，她不会突然跳一下。

三个细节：

- 让鼠标穿过去的窗口，根本收不到鼠标按键的消息。所以程序直接去问 Windows 按键是不是按着。
- 如果在 Windows 设置里把鼠标左右键对调了（左手使用），程序会跟着这个设置走。
- 只有当她的窗口在那一点确实是最前面的窗口时，才会开始拖动。如果那里有别的窗口挡着她，这次点击就属于那个窗口。

## ⚠️ 限制

- 剪影总是稍微旧一点，因为拷贝送到需要时间。她站着时一帧里移动不到一个像素，这没有影响。伸懒腰时手动得快，剪影会比画面慢几个像素。
- 精确到两个屏幕像素，因为它只有窗口的一半大。
- 这一页只讲鼠标主键。另一个键见[右键菜单](right-click-menu.zh.md)。

## 📂 代码在哪

| 文件 | 位置 | 做什么 |
| --- | --- | --- |
| [`DesktopPresent.shader`](../../unity/Assets/Tsukumo/Desktop/Shaders/DesktopPresent.shader) | `Mask` 这一段 | 画出剪影 |
| [`DesktopCompanion.cs`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | `Present`、`ReadMask` | 要一份拷贝，送到之后保存下来 |
| | `IsOnBody` | 查鼠标下面的那一点 |
| | `Update` | 上面两张图里的判断 |
| [`NativeWindow.cs`](../../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) | `TryGetCursor`、`PrimaryButtonDown` | 向 Windows 询问鼠标的情况 |
| | `SetClickThrough` | 拨那个开关 |
| | `IsFrontAt` | 检查她的窗口在某一点是不是在最前面 |
