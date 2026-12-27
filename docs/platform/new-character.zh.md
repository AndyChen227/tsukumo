<p align="right"><a href="new-character.md"><img src="../assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../../README.zh.md) › [📘 文档](../README.zh.md) › [🌱 7 · 平台构想](README.zh.md) › 🎭 新角色清单</sub>

# 🎭 新角色清单

> **一句话：最少只要一个 VRM 模型文件。其他的都是锦上添花。**

先看这一页再去找素材，免得找了一大堆，最后发现用不了。

> 🚧 有一部分现在就能用，有一部分是计划。✅ 现在就能用 · 📌 已经决定，还没做 · 💭 还在想

## 🧾 需要准备什么

| 材料 | 必须吗 | 没有会怎样 |
| --- | :-: | --- |
| 🧍 **一个 VRM 模型**：她的样子 | **必须** | 没法显示 |
| 🪪 `character.json`：名字、性格、说话语气 | 必须，以后可以自动生成 📌 | 用一份默认的性格 📌 |
| 💬 `lines.json`：现成的台词 | 可选 | 用通用台词 📌 |
| 👗 更多衣服：每套一个 VRM | 可选 | 只有一套衣服 |
| 💃 她专属的动作 | 可选 💭 | 用大家共用的动作 |

目前 `character.json` 还要自己写，照着抄就行：[角色文件夹](../character-format.zh.md)。

## 📁 放在哪里 ✅

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    root["📁 characters"] --> me["📁 你的角色"]
    me --> cj["🪪 character.json<br>她是谁"]
    me --> lj["💬 lines.json<br>现成的台词"]
    me --> out["📁 outfits<br>她的衣服"]
    out --> o1["📁 日常<br>里面放 model.vrm"]
    out --> o2["📁 睡衣<br>里面放 model.vrm"]
    out --> o3["📁 名字随便起<br>里面放 model.vrm"]
```

**一个角色一个文件夹**，素材再多也不会乱。想分享给朋友，把整个文件夹打包就行。

## 💃 动作要自己做吗？不用

所有 VRM 角色都有**同一套骨架**，骨头的名字也一样。动作记的是“上臂抬起多少度”，不是“手移动到哪个位置”，所以高个子、矮个子都能用同一个动作。

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    move["💃 伸懒腰<br>上臂抬高、后背伸展"] --> std["🦴 标准骨架<br>每个 VRM 都有"]
    std --> a["🧍 高个子角色"]
    std --> b["🧒 矮个子角色"]
    std --> c["🎭 你的角色"]
```

- 这种做法叫**动作重定向**（retargeting）。VRM 官方还有一种专门存动作的文件，叫 [VRM Animation](https://vrm.dev/en/vrma/)，同一个文件可以用在任何 VRM 角色上。
- 表情也有标准名字，比如开心、生气、难过、眨眼。
- 身材特别夸张的角色，动作可能会穿帮，比如手碰到裙子，要试过才知道。

## 🔍 去哪里找 VRM

| 办法 | 适合谁 | 说明 |
| --- | --- | --- |
| 🎨 [VRoid Studio](https://vroid.com/en/studio) | 想要自己的原创角色 | 免费软件，像游戏里捏脸一样做，可以导出 VRM |
| 🖼️ [VRoid Hub](https://hub.vroid.com/en) | 想找现成的 | 角色分享网站。不是每个都能下载，先看作者写的条件 |
| 🧑‍🎨 请人做 | 有明确想法 | 说清楚要 **VRM 格式**，并谈好使用许可 |

下面这些**不能直接用**：一张图片、只有 `.fbx`、`.obj` 或 `.glb` 的模型。它们要先转换成 VRM，这需要会用 3D 软件。

## 📜 怎么看使用许可

VRM 文件和 VRoid Hub 的页面上，都可以写明作者允许做什么。按你要做的事，看对应的那一条：

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    q1{"作者允许<br>别人使用吗"} -- "不允许" --> no["🚫 换一个"]
    q1 -- "允许" --> q2{"要把模型文件<br>发给别人吗"}
    q2 -- "不发，自己用" --> ok["✅ 放进你的文件夹"]
    q2 -- "要发" --> q3{"允许再分发吗<br>（redistribution）"}
    q3 -- "不允许" --> self["🔒 只能自己用"]
    q3 -- "允许" --> q4["✅ 可以分享<br>要求署名就写上作者"]
```

| 页面上的词 | 意思 |
| --- | --- |
| Avatar use | 谁可以使用这个角色 |
| Redistribution | 能不能把文件再发给别人 |
| Alterations | 能不能修改 |
| Commercial use | 能不能用来赚钱 |
| Attribution | 要不要写上作者的名字 |

没有写明，就当作不允许，先去问作者。放进 `characters/` 的新角色默认不会上传到 GitHub，[原因在这里](../character-format.zh.md#-新角色默认是私人的)。

## 🩺 自动体检：放进去，她告诉你缺什么 📌

计划在“切换角色和衣服”那一步一起做。缺了东西不会报错或崩溃，而是用默认的顶上，并用大白话告诉你。

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    put["📁 放进一个新角色"] --> m{"有 VRM 模型吗"}
    m -- "没有" --> stop["💬 “我找不到模型文件，<br>请放进 outfits 里”"]
    m -- "有" --> c{"其他的都齐吗"}
    c -- "齐了" --> go["✅ 直接使用"]
    c -- "缺一些" --> fill["🩹 用默认的顶上"]
    fill --> tell["💬 “这个模型没有惊讶的表情，<br>惊讶时我会用平静代替”"]
    tell --> go
```
