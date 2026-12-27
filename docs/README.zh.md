<p align="right"><a href="README.md"><img src="assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../README.zh.md) › 📘 文档</sub>

# 📘 文档

这些页面讲的是：Tsukumo 是什么，它是怎么一步一步做出来的，每个功能是怎么实现的。它们是写给只对计算机有初步了解的读者看的。每个专门的词在第一次出现时都会解释，名词表里还会再解释一遍。

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    p1["🗺️ 1 · 项目规划"] --> p2["🧩 2 · 整体结构"]
    p2 --> p3["📓 3 · 制作日志"]
    p3 --> p4["⚙️ 4 · 功能详解"]
    p4 --> p5["🎭 5 · 角色文件夹"]
    p6["📖 6 · 名词表"] -.- p2
    p6 -.- p3
    p6 -.- p4
    p1 --> p7["🌱 7 · 平台构想<br>以后的样子"]
```

| | 页面 | 回答什么问题 |
| :-: | --- | --- |
| 🗺️ | [1 · 项目规划](plan.zh.md) | 它要做成什么样？分几个阶段？为什么是这个顺序？ |
| 🧩 | [2 · 整体结构](architecture.zh.md) | 有哪些部分？它们怎么配合？ |
| 📓 | [3 · 制作日志](journal/README.zh.md) | 每一步是怎么做的？出过什么问题？怎么解决的？ |
| ⚙️ | [4 · 功能详解](features/README.zh.md) | 每个功能做什么？原理是什么？代码在哪？ |
| 🎭 | [5 · 角色文件夹](character-format.zh.md) | 角色是怎么存放的？怎么加入自己的角色？ |
| 📖 | [6 · 名词表](glossary.zh.md) | 这个词是什么意思？ |
| 🌱 | [7 · 平台构想](platform/README.zh.md) | 以后别人怎么给她加功能、加角色、接硬件？ |

## 🧭 从哪里开始看

| 如果你…… | 可以看 |
| --- | --- |
| 只有两分钟 | [首页](../README.zh.md)，然后是[项目规划](plan.zh.md) |
| 想知道它是怎么做出来的 | [制作日志](journal/README.zh.md)，从第 1 步开始 |
| 想看懂代码 | 先看[整体结构](architecture.zh.md)，再看[功能详解](features/README.zh.md) |
| 想试用，或者加一个角色 | [程序](../unity/README.zh.md)和[角色文件夹](character-format.zh.md) |
| 想知道以后会变成什么样 | [平台构想](platform/README.zh.md) |
| 遇到不认识的词 | [名词表](glossary.zh.md) |

## ✍️ 这些页面怎么保持真实

- **文档写完，一步才算做完**：我验收一步之后，先把这一步的日志和功能页面写好，再开始下一步。
- **只写发生过的事**：日志是根据每一步的记录、提交记录和代码写的。还没做的功能，一律写成计划。
- **真实的画面**：截图来自运行中的程序，用的是示例角色。如果一张图是特意重现出来的故障，图注里会写明。
- **两种语言**：每一页都有英文和中文，右上角的按钮可以切换。

## 🎨 关于图

| 种类 | 用什么做的 | 在哪里 |
| --- | --- | --- |
| 流程图和结构图 | [Mermaid](https://mermaid.js.org/)，以文字的形式写在页面里，由 GitHub 画出来 | 各个页面里 |
| 带小精灵的插图 | [`assets/draw.py`](assets/draw.py) 和 [`assets/draw_platform.py`](assets/draw_platform.py)，两个很小的 Python 脚本 | [`assets/`](assets) |
| 截图和对比图 | 程序本身 | [`assets/`](assets) |

`draw.py` 还会统计[项目规划](plan.zh.md)里的勾选框，用来画进度图。在中英文两页都勾选之后，运行 `python docs/assets/draw.py` 即可更新。
