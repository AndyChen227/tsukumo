<!-- Home page: what Tsukumo is and where it stands -->

<p align="right"><a href="README.md"><img src="docs/assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<div align="center">

# 👻 Tsukumo

**住在你电脑里的小精灵。她站在你的桌面上，始终在其他窗口的上面。**<br>
以后她会聊天、调侃、提醒你、给你打气，而且**你用大白话就能给她加新功能**。我正在一步一步做，每一步都先测试再往下走。

<img src="docs/assets/desktop.png" alt="程序的两张截图：示例角色 A 和示例角色 C 站在纯色测试背景前面，周围没有窗口边框" width="85%">

[📘 文档](docs/README.zh.md) &nbsp;·&nbsp; [💻 程序](unity/README.zh.md) &nbsp;·&nbsp; [🎭 角色](characters/README.zh.md) &nbsp;·&nbsp; [🗺️ 规划](docs/plan.zh.md)

</div>

<sub>名字来自日本民间传说里的"付喪神"（tsukumogami）：用久了的物品会醒来，有自己的灵魂。上图是程序在纯色测试背景前的真实截图，两个示例角色由 pixiv 的 VRoid Project 制作。</sub>

## 🚦 现在做到哪了

<img src="docs/assets/progress.zh.svg" alt="有七个站点的进度路线，进度由项目规划统计" width="100%">

| | 部分 | 目前情况 |
| :-: | --- | --- |
| ✅ | 🪟 站在桌面上 | 背景透明、始终在最上层、可以拖动，点她身体以外的地方会点到后面的程序。在两块缩放不同的屏幕上测试过 |
| ✅ | 🎭 示例角色 | 自带两个角色，程序启动时会读取。运行中切换还没做 |
| ✅ | 💃 动作和表情 | 她会呼吸、眨眼，像真人一样站着，会十七个动作，每个动作里脸和身体是一起变的。在她身上点右键有菜单 |
| ⏳ | 💬 聊天、主动开口 | 还没做 |
| ⏳ | ⏰ 提醒和作业清单 | 计划中 |

## 🌱 她要成为什么：一个用大白话就能扩展的桌宠平台

<img src="docs/assets/platform.zh.svg" alt="计划：三样东西可以加到她身上。形象是一个文件夹，功能是一段大白话，硬件会发来消息" width="100%">

每个人想要的桌宠都不一样：学生要作业清单，有人要按时吃药，有人要记账。所以我只做她本人和几个示范，其他功能由你自己加，不用会编程。

> 🚧 这是计划。目前能用的是上面打勾的部分，角色文件夹已经可以自己加。

→ [看完整的平台构想](docs/platform/README.zh.md)，里面几乎都是图

## 🧭 一张图看懂整个想法

绿色的框是现在已经有的，虚线框是计划中的。为什么是这个顺序，见[项目规划](docs/plan.zh.md)。

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    subgraph today["✅ 现在已经有的"]
        direction TB
        t1["📁 一个角色文件夹"]:::done --> t2["🎭 程序启动时<br>把她读出来"]:::done
        t2 --> t3["🪟 透明的窗口<br>只显示她本人"]:::done
        t3 --> t4["🖱️ 她始终在最上层<br>可以拖动"]:::done
        t4 --> t5["💃 她会动、会眨眼<br>能换表情"]:::done
    end
    subgraph later["⏳ 计划中，按这个顺序做"]
        direction TB
        p2["💬 我打字，她回答"]:::plan --> p3["🧰 用大白话加功能<br>比如提醒、作业清单、记账"]:::plan
        p3 --> p4["🗣️ 对她说一句<br>她就学会新功能"]:::plan
        p4 --> p5["🤫 她知道什么时候该开口"]:::plan
        p5 --> p6["🥤 硬件，比如一个杯垫"]:::plan
        p6 --> p7["🎁 下载就能用<br>🛍️ 创意工坊"]:::plan
    end
    today -- "接下来" --> later
    classDef done fill:#d3f9d8,stroke:#2f9e44,color:#1b1b1b
    classDef plan fill:#ffffff,stroke:#868e96,color:#495057,stroke-dasharray: 5 4
```

## 🪟 目前最有意思的部分

<img src="docs/assets/window.zh.svg" alt="四步：普通窗口，去掉边框，背景透明，点身体以外的地方会点到后面的程序" width="100%">

- 🖱️ **只有点到她身上才有反应**：程序会检查鼠标下面的画面，所以连两腿之间的空隙，点下去也会点到后面的程序。[原理](docs/features/mouse-and-dragging.zh.md)
- 🪜 **边缘平滑，又不丢透明**：常用的平滑方法会抹掉透明信息，所以改成把画面放大到三倍来画，再缩小取平均。[原理](docs/features/smooth-edges.zh.md)
- 🖥️ **两块屏幕，一样大小**：她移到缩放不同的屏幕时，Windows 会改变她的大小，程序会把大小改回来。[原理](docs/features/position-and-screens.zh.md)
- 💃 **动作是算出来的，不是录好的**：呼吸、眨眼和每一个动作都由代码每一帧现算，所以换一个人形模型照样能用。[原理](docs/features/movements.zh.md)
- 🔌 **留好了接口**：加一个新动作、支持另一种做表情的模型，都只需要写自己的那一小块。[在哪里](docs/architecture.zh.md#-可以往上加东西的地方)

→ [每个功能的详细说明](docs/features/README.zh.md)

## 📚 完整的故事

这些文档是按“只对计算机有初步了解的人也能看懂”来写的。

| | 页面 | 内容 |
| :-: | --- | --- |
| 🗺️ | [1 · 项目规划](docs/plan.zh.md) | 她要做成什么样，分哪七个阶段，为什么是这个顺序 |
| 🧩 | [2 · 整体结构](docs/architecture.zh.md) | 程序有哪些部分、它们怎么配合，用图来说明 |
| 📓 | [3 · 制作日志](docs/journal/README.zh.md) | 每一个做完的步骤：目标、做法、遇到的问题、怎么解决的、学到了什么 |
| ⚙️ | [4 · 功能详解](docs/features/README.zh.md) | 每个功能做什么、原理是什么、代码在哪 |
| 🎭 | [5 · 角色文件夹](docs/character-format.zh.md) | 角色是怎么存放的，怎么加入自己的角色 |
| 📖 | [6 · 名词表](docs/glossary.zh.md) | 所有专门的词，用大白话解释 |
| 🌱 | [7 · 平台构想](docs/platform/README.zh.md) | 以后怎么用大白话加功能、怎么加角色、怎么接硬件，还有创意工坊 |

## 🗂️ 仓库里有什么

| <a href="docs/README.zh.md"><img src="docs/assets/folder-docs.svg" alt="docs" width="150"></a> | <a href="unity/README.zh.md"><img src="docs/assets/folder-unity.svg" alt="unity" width="150"></a> | <a href="characters/README.zh.md"><img src="docs/assets/folder-characters.svg" alt="characters" width="150"></a> |
| :-: | :-: | :-: |
| **[`docs/`](docs/README.zh.md)** | **[`unity/`](unity/README.zh.md)** | **[`characters/`](characters/README.zh.md)** |
| 项目规划、制作日志、每个功能的说明、名词表 | 程序本体，以及怎么打开 | 两个示例角色和它们的使用条款 |

## 🤝 和 AI 一起做，由我来决定

这个项目是我和 AI 助手 Claude 一起做的。到目前为止代码由 Claude 编写，提交记录里也写明了。我负责的是决定、测试和验收：

- 🎯 **她是什么样的**：一个嘴硬心软的伙伴，第一版只用文字，站在桌面上，而不是待在聊天窗口里。
- 🧪 **什么时候算做完**：每一步我都在自己的电脑上试过，我验收后才开始下一步。
- 👗 **角色怎么组织**：一个角色一个文件夹，衣服的名字随便起，没有固定分类。
- 📓 **不藏着**：[制作日志](docs/journal/README.zh.md)里也写了每一步出过的问题。文档写完，一步才算做完。
- 🤖 **AI 照着框架做**：框架先定好，Claude 一次只做一步，框架里没有的先问我。这些规矩写在给它看的[开工须知](CLAUDE.zh.md)里。

---

<sub>代码和文档采用 [MIT 许可证](LICENSE)。两个示例角色模型**不**在其中，它们的版权属于 pixiv Inc.，按 [pixiv 自己的条款](characters/NOTICE.md)使用。</sub>
