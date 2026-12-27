<p align="right"><a href="README.md"><img src="../assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../../README.zh.md) › [📘 文档](../README.zh.md) › ⚙️ 4 · 功能详解</sub>

# ⚙️ 4 · 功能详解

每个功能单独一页，每一页都有同样的三部分：

| | 部分 | 回答什么问题 |
| :-: | --- | --- |
| 👀 | 它做什么 | 作为使用者，我看到的是什么？ |
| 🧠 | 原理 | 背后的思路是什么？配图说明 |
| 📂 | 代码在哪 | 在哪个文件、哪个函数里？ |

## ✅ 已完成并测试过

| | 功能 | 一句话 |
| :-: | --- | --- |
| 🪟 | [透明窗口](transparent-window.zh.md) | 只看得到角色本人，没有边框，也没有背景 |
| 🪜 | [平滑的边缘](smooth-edges.zh.md) | 她的轮廓没有锯齿，也没有发白的边 |
| 🖱️ | [鼠标和拖动](mouse-and-dragging.zh.md) | 按住身体可以拖动，点她旁边会点到后面的程序 |
| 📍 | [她站在哪里](position-and-screens.zh.md) | 屏幕右下角，脚踩任务栏，始终在最上层，在每块屏幕上一样大 |
| 🎭 | [读取角色](character-loading.zh.md) | 程序启动时读取一个角色文件夹 |
| 💃 | [动作](movements.zh.md) | 她会呼吸、眨眼，像真人一样站着，会十七个动作，隔一会儿自己做一个小的 |
| 😊 | [表情](expressions.zh.md) | 每个动作带着自己的表情，做到一半还会变，不管模型的脸是哪一种 |
| 📋 | [右键菜单](right-click-menu.zh.md) | 在她身上点右键：点哪个动作，她就做一遍；还有退出 |
| 📦 | [打包成程序](building-the-app.zh.md) | 点一下菜单，就把项目变成可以双击打开的程序 |

它们之间的关系：

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    build["📦 打包成程序"] --> start(["程序启动"])
    start --> load["🎭 读取角色"]
    start --> win["🪟 透明窗口"]
    load --> move["💃 动作"]
    load --> face["😊 表情"]
    win --> edges["🪜 平滑的边缘"]
    win --> place["📍 她站在哪里"]
    edges --> mouse["🖱️ 鼠标和拖动"]
    place --> mouse
    mouse --> menu["📋 右键菜单"]
    move --> menu
    face --> menu
```

## ⏳ 计划中，还没做

这些功能还没有单独的页面，因为还没有东西可讲。每验收一个功能，就写一页。先后顺序见[项目规划](../plan.zh.md)。

| | 功能 | 阶段 |
| :-: | --- | :-: |
| 💬 | 打字聊天，用文字气泡回答 | 1 |
| 🗯️ | 主动开口 | 1 |
| 🔀 | 运行中切换角色和衣服 | 1 |
| ⏰ | 提醒和作业清单 | 2 |
| 🤫 | 知道什么时候该开口 | 3 |
| 🥤 | 硬件，比如能感应喝水的杯垫 | 4 |
