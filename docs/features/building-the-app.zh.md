<p align="right"><a href="building-the-app.md"><img src="../assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../../README.zh.md) › [📘 文档](../README.zh.md) › [⚙️ 功能详解](README.zh.md) › 📦 打包成程序</sub>

# 📦 打包成程序

## 👀 它做什么

在 Unity 里点一个菜单，就能把项目变成一个程序：**Tsukumo → Build desktop app from open scene**。完成后会打开一个文件夹，里面有 `Tsukumo.exe`。这个程序可以独立运行，不需要开着 Unity。

## 🧠 原理

### “打包”是什么意思

仓库里放的是**源文件**：文本形式的代码、场景、设置。电脑没法直接运行这些东西。**打包**（build）就是把代码翻译好，再把所有东西装成 Windows 能运行的文件。

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    subgraph src["📁 仓库里"]
        code["代码"]
        scene["场景"]
        set["设置"]
        chars["characters/"]
    end
    code --> build{{"🔨 打包"}}
    scene --> build
    set --> build
    build --> exe
    chars -- "原样复制" --> out
    subgraph app["📁 unity/Builds/场景名/"]
        exe["Tsukumo.exe<br>和它需要的文件"]
        out["characters/"]
    end
```

### 这个菜单按顺序做了什么

| | 步骤 | 为什么 |
| :-: | --- | --- |
| 1 | 检查场景的相机上有没有 `DesktopCompanion` 这个部件 | 没有的话，打包出来的就是一个普通窗口。这时会弹出提示，告诉你该加什么 |
| 2 | 询问要不要保存场景 | 打包用的是保存下来的场景，不是屏幕上正显示的样子 |
| 3 | 写入透明窗口需要的设置 | 见下面的表。这样就不用靠人去记 |
| 4 | 让 Unity 打包出 64 位的 Windows 程序 | |
| 5 | 把角色文件夹复制到程序旁边 | 只有场景会读取角色时才做。见下文 |
| 6 | 打开文件夹 | 方便找到文件 |

### 第 3 步写入的设置

| 设置 | 值 | 为什么 |
| --- | --- | --- |
| Flip model 交换链 | 关 | 不然窗口会失去透明。见[透明窗口](transparent-window.zh.md) |
| 保留帧缓冲的 alpha | 开 | 原因同上 |
| 窗口 | 317 × 529，不全屏 | 只是刚启动那一瞬间的大小，真正的大小由程序启动后自己算 |
| 可调整大小、切换全屏 | 关 | 避免不小心把她拉变形 |
| 后台运行 | 开 | 你在用别的程序时，她也要继续运行 |
| 只允许运行一个 | 开 | 启动两次不会出现两个角色 |

### 为什么角色放在程序旁边

角色**没有**装进 `Tsukumo.exe`，而是被复制到它旁边的一个文件夹里：

```text
unity/Builds/Main/
  Tsukumo.exe
  Tsukumo_Data/          程序需要的内容，由 Unity 生成
  UnityPlayer.dll        Unity 自己的部分
  characters/
    NOTICE.md            示例模型的使用条款跟着模型一起走
    sample-a/
    sample-c/
```

这样增加或更换角色都不用重新打包。只要文件夹里有 `character.json`，就会被复制。

## ⚠️ 限制

- 只能打包 64 位 Windows 程序，而且需要装有 Unity 2021.3。
- 复制这一步会带上 `characters/` 里**所有**含有 `character.json` 的文件夹，包括没有放上 GitHub 的那些。把打包好的程序交给别人之前，先看一眼它的 `characters` 文件夹。
- `unity/Builds/` 这个文件夹被 git 忽略。程序是用源文件做出来的东西，不属于仓库。
- 程序没有窗口边框，所以也没有用来关闭的 ✕。要关闭它，在她身上点右键，选“退出”，见[右键菜单](right-click-menu.zh.md)。

## 📂 代码在哪

| 文件 | 函数 | 做什么 |
| --- | --- | --- |
| [`DesktopBuilder.cs`](../../unity/Assets/Tsukumo/Editor/DesktopBuilder.cs) | `BuildOpenScene` | 菜单本身，第 1、2、6 步 |
| | `ApplyPlayerSettings` | 第 3 步 |
| | `Build` | 第 4 步 |
| | `CopyCharacters` | 第 5 步 |

想自己试一试：见[程序那一页](../../unity/README.zh.md#-试一试)。
