<p align="right"><a href="ai-models.md"><img src="../assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../../README.zh.md) › [📘 文档](../README.zh.md) › [🌱 7 · 平台构想](README.zh.md) › 🔑 AI 模型和钥匙</sub>

# 🔑 AI 模型和钥匙

> **一句话：她的“脑子”可以换，用哪家的 AI 由你选。没有 AI，她也能动、能提醒。**

> 🚧 计划中，从[项目规划](../plan.zh.md)的“打字聊天”那一步开始做。✅ 现在就能用 · 📌 已经决定，还没做 · 💭 还在想

## 🚪 为什么手机上的 AI App 不能直接用

各家 AI 都有两扇门：

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    you["🙋 你"] --> app["📱 App 和网页<br>给人聊天用"]
    her["👻 Tsukumo"] --> api["🔌 API<br>给程序用"]
    app --> m["☁️ 同一家公司的 AI"]
    api --> m
    key["🔑 key"] -.-> api
```

- **API** 是专门给程序走的门。
- **key** 是开这扇门的钥匙，一长串字母和数字。谁拿到它，谁就能用你的额度，所以不要发给别人。
- 在 App 里买了会员，**不等于**有了 key。两边一般是分开算钱的。

## 🌍 四家预设，其他家自己填 📌

<img src="../assets/settings.zh.svg" alt="设置页示意图：选一家模型，粘贴 key，点测试连接，然后她说连上了" width="100%">

<sub>示意图，不是真实界面，设置页还没做。</sub>

| 预设 | 来自 |
| --- | --- |
| DeepSeek | 中国 |
| 通义千问（Qwen） | 中国 |
| Claude | 美国 |
| GPT | 美国 |

选两家中国的、两家美国的，是希望在哪里的人都方便用。桌宠聊天用各家最基础的模型就够了。

用其他家也可以，自己填三样东西：

| 填什么 | 大白话 |
| --- | --- |
| 地址 | 去哪里找这家 AI |
| key | 开门的钥匙 |
| 模型名 | 要找这家的哪一个 AI |

<details>
<summary>🔧 技术说明：为什么填三样就够</summary>

很多厂商的 API 都支持同一种格式，叫“OpenAI 兼容接口”，程序只要会说这一种“话”。[DeepSeek](https://api-docs.deepseek.com/) 和[通义千问](https://help.aliyun.com/zh/model-studio/compatibility-of-openai-with-dashscope)都提供这种接口。

Claude 也提供，但[官方说明](https://platform.claude.com/docs/en/cli-sdks-libraries/libraries/openai-sdk)里写着它主要用于测试和比较，不建议长期使用。所以 Claude 可能要单独写一份连接代码。对使用的人来说没有区别，照样是选一下、粘贴 key。（2026 年 12 月查证）
</details>

## 🔋 没有 key 能做什么 📌

| | 没有 key | 有 key |
| --- | :-: | :-: |
| 站在桌面上、可以拖动 | ✅ 现在就能用 | ✅ 现在就能用 |
| 动作和表情 | ✅ 现在就能用 | ✅ 现在就能用 |
| 到点提醒 | 📌 用现成台词 | 📌 每次说法不同 |
| 打字聊天 | — | 📌 |
| 对她说，让她学新功能 | — | 📌 |

所以第一次用的人，下载、双击就能看到她。想聊天了，再去弄 key。

## 👣 第一次使用会是什么样 📌

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    open["🖱️ 双击打开"] --> see["👻 她出现了，跟你打招呼"]
    see --> want{"想和她聊天吗"}
    want -- "先不用" --> fine["提醒和动作照常可用"]
    want -- "想" --> pick["选一家模型"]
    pick --> guide["跟着教程拿到 key<br>粘贴进来"]
    guide --> test["点“测试连接”"]
    test --> r{"通了吗"}
    r -- "通了" --> chat["💬 开始聊天"]
    r -- "没通" --> why["用大白话告诉你原因<br>比如“key 少复制了一位”"]
    why --> guide
```

- **教程由我自己写**，按上面四家来写。写在发布之前，因为各家的价格和免费额度常常变，写早了会过时。每一篇都会标明更新日期。
- **我不会提供公用的 key**。费用会全算在一个人头上，也容易被滥用。
- **key 只存在你自己的电脑里**，不进仓库，也不发在聊天里。
