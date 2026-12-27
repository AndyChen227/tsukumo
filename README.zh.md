<!-- Home page: what Tsukumo is and where it stands -->

<p align="right"><a href="README.md"><img src="docs/assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<div align="center">

# 👻 Tsukumo

**住在你电脑里的小精灵。她站在你的桌面上，始终在其他窗口的上面。**<br>
以后她会聊天、调侃、提醒你、给你打气。我正在一步一步做，每一步都先测试再往下走。

<img src="docs/assets/desktop.png" alt="程序的两张截图：示例角色 A 和示例角色 C 站在纯色测试背景前面，周围没有窗口边框" width="85%">

[📘 文档](docs/README.zh.md) &nbsp;·&nbsp; [💻 程序](unity/README.zh.md) &nbsp;·&nbsp; [🎭 角色](characters/README.zh.md) &nbsp;·&nbsp; [🗺️ 路线图](docs/roadmap.zh.md)

</div>

<sub>名字来自日本民间传说里的"付喪神"（tsukumogami）：用久了的物品会醒来，有自己的灵魂。上图是程序在纯色测试背景前的真实截图，两个示例角色由 pixiv 的 VRoid Project 制作。</sub>

## 🚦 现在做到哪了

<img src="docs/assets/progress.zh.svg" alt="有五个站点的进度路线，进度由路线图统计" width="100%">

| | 部分 | 目前情况 |
| :-: | --- | --- |
| ✅ | 🪟 站在桌面上 | 背景透明、始终在最上层、可以拖动，点她身体以外的地方会点到后面的程序。在两块缩放不同的屏幕上测试过 |
| ✅ | 🎭 示例角色 | 自带两个角色，程序启动时会读取。运行中切换还没做 |
| ⏳ | 💃 动作和表情 | 还没做 |
| ⏳ | 💬 聊天、主动开口 | 还没做 |
| ⏳ | ⏰ 提醒和作业清单 | 计划中 |

## 🪟 目前最有意思的部分

<img src="docs/assets/window.zh.svg" alt="四步：普通窗口，去掉边框，背景透明，点身体以外的地方会点到后面的程序" width="100%">

- 🖱️ **只有点到她身上才有反应**：程序会检查鼠标下面的画面，所以连两腿之间的空隙，点下去也会点到后面的程序。
- 🪜 **边缘平滑，又不丢透明**：常用的平滑方法会抹掉透明信息，所以改成把画面放大到三倍来画，再缩小取平均。
- 🖥️ **两块屏幕，一样大小**：她移到缩放不同的屏幕时，Windows 会改变她的大小，程序会把大小改回来。

→ [一步一步看原理](docs/how-it-works.zh.md)

## 🗂️ 仓库里有什么

| <a href="docs/README.zh.md"><img src="docs/assets/folder-docs.svg" alt="docs" width="150"></a> | <a href="unity/README.zh.md"><img src="docs/assets/folder-unity.svg" alt="unity" width="150"></a> | <a href="characters/README.zh.md"><img src="docs/assets/folder-characters.svg" alt="characters" width="150"></a> |
| :-: | :-: | :-: |
| **[`docs/`](docs/README.zh.md)** | **[`unity/`](unity/README.zh.md)** | **[`characters/`](characters/README.zh.md)** |
| 透明窗口的原理、角色文件夹的格式、路线图 | 程序本体，以及怎么打开 | 两个示例角色和它们的使用条款 |

## 🤝 和 AI 一起做，由我来决定

这个项目是我和 AI 助手 Claude 一起做的。到目前为止代码由 Claude 编写，提交记录里也写明了。我负责的是决定、测试和验收：

- 🎯 **她是什么样的**：一个嘴硬心软的伙伴，第一版只用文字，站在桌面上，而不是待在聊天窗口里。
- 🧪 **什么时候算做完**：每一步我都在自己的电脑上试过，我验收后才开始下一步。
- 👗 **角色怎么组织**：一个角色一个文件夹，衣服的名字随便起，没有固定分类。

---

<sub>代码和文档采用 [MIT 许可证](LICENSE)。两个示例角色模型**不**在其中，它们的版权属于 pixiv Inc.，按 [pixiv 自己的条款](characters/NOTICE.md)使用。</sub>
