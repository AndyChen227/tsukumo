<p align="right"><a href="character-format.md"><img src="assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../README.zh.md) › [📘 文档](README.zh.md) › 🎭 5 · 角色文件夹</sub>

# 🎭 5 · 角色文件夹

一个文件夹就是一个角色。这一页讲文件夹里放什么、程序现在已经用到哪些部分，以及怎么加一个自己的角色。

> 🚧 程序目前会读取 `name`、`defaultOutfit` 和那套衣服的 `model.vrm`。这一页的其他内容是为还没做的功能准备的，以后可能调整。

## 🗂️ 结构

```text
characters/
  my-character/              文件夹的名字就是角色的 ID
    character.json           她是谁
    lines.json               现成的台词
    outfits/
      everyday/              每套衣服一个文件夹，名字随意
        model.vrm
      pajamas/
        model.vrm
```

衣服叫什么、有几套，都由你决定，没有“夏装”“冬装”这类固定分类。这是我自己提的要求：衣服应该是我想做什么就做什么。

## 🔍 谁来读哪一部分

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    subgraph folder["📁 characters/my-character/"]
        cj["character.json<br>name、defaultOutfit"]
        cp["character.json<br>personality、tone"]
        lines["lines.json"]
        def["outfits/ 默认的那一套<br>model.vrm"]
        other["outfits/ 其他几套<br>model.vrm"]
    end
    cj --> loader["🎭 角色读取器<br>已完成"]:::done
    def --> loader
    cp -.-> chat["💬 聊天<br>计划中"]:::plan
    lines -.-> chat
    other -.-> switch["🔀 切换衣服<br>计划中"]:::plan
    classDef done fill:#d3f9d8,stroke:#2f9e44,color:#1b1b1b
    classDef plan fill:#ffffff,stroke:#868e96,color:#495057,stroke-dasharray: 5 4
```

## 📝 `character.json`

```json
{
  "name": "Mochi",
  "personality": "嘴硬心软",
  "tone": "句子短，带一点调侃",
  "defaultOutfit": "everyday"
}
```

| 值 | 含义 | 现在用到了吗 |
| --- | --- | :-: |
| `name` | 她的名字。程序会读，但目前还没有显示在任何地方 | ✅ |
| `defaultOutfit` | 启动时读取哪个衣服文件夹 | ✅ |
| `personality` | 给聊天功能用的简短性格描述 | ⏳ |
| `tone` | 她说话的方式 | ⏳ |

## 💬 `lines.json`

不用询问 AI 模型就能说的台词，按使用的时机分组：

```json
{
  "greeting": ["哦，你回来了。"],
  "idle": ["你盯着那个看了好一会儿了。"]
}
```

程序目前还不读这个文件。

## ➕ 加一个自己的角色

> 🧾 还没找好素材？先看[新角色清单](platform/new-character.zh.md)：需要准备什么、去哪里找、怎么看使用许可。

| | 步骤 | 说明 |
| :-: | --- | --- |
| 1 | 准备一个 VRM 格式的模型 | [VRoid Studio](https://vroid.com/en/studio) 是免费工具，可以导出这种格式。如果模型是别人的作品，先看清它的使用条款 |
| 2 | 建文件夹 | `characters/my-character/outfits/everyday/`。名字建议用小写英文字母、数字和连字符 |
| 3 | 放入模型 | 文件名必须是 `model.vrm` |
| 4 | 写 `character.json` | 照上面的例子抄。`defaultOutfit` 必须和你的衣服文件夹同名 |
| 5 | 在 Unity 里试 | 在场景里选中相机，把你的文件夹名填进 **Character Id**，按 ▶ |
| 6 | 在桌面上试 | 重新打包一次，或者把你的文件夹复制到程序旁边的 `characters` 里，然后用 `-character my-character` 启动 |

要加一套衣服，就在 `outfits/` 里再建一个文件夹，放进它自己的 `model.vrm`。目前程序只会读取 `defaultOutfit` 指定的那一套。

## 🔒 新角色默认是私人的

除了两个示例角色，`characters/` 里的所有文件夹都会被 git 忽略。所以你加的角色在上传时**不会**被带上，哪怕你把这件事忘了。

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    new["characters/ 里的新文件夹"] --> q{"在 .gitignore 里<br>被列为例外了吗"}
    q -- "没有，默认如此" --> stay["🔒 留在你的电脑里"]
    q -- "有，是特意加的" --> up["🌍 上传到 GitHub"]
```

想公开一个角色，就在 [`.gitignore`](../.gitignore) 里示例角色那几行旁边，为它加一行。只有你有权分享的模型才可以这样做。为什么这样规定，见[制作日志第 4 步](journal/04-public-repo-and-samples.zh.md)。

## 📂 在哪里可以看到

- [`characters/`](../characters/README.zh.md)：两个示例角色，可以当作现成的例子
- [读取角色](features/character-loading.zh.md)：程序拿到这个文件夹之后做什么
