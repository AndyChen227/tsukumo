<p align="right"><a href="ai-models.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [🌱 7 · The platform idea](README.md) › 🔑 AI models and keys</sub>

# 🔑 AI models and keys

> **In one sentence: her "brain" can be exchanged, and you choose whose AI it is. Without an AI, she still moves and reminds you.**

> 🚧 Planned, starting with the step "typed chat" of the [project plan](../plan.md). ✅ works today · 📌 decided, not built yet · 💭 still an idea

## 🚪 Why the AI app on your phone cannot be used

Every AI company has two doors:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    you["🙋 You"] --> app["📱 App and website<br>for people"]
    her["👻 Tsukumo"] --> api["🔌 API<br>for programs"]
    app --> m["☁️ The same company's AI"]
    api --> m
    key["🔑 key"] -.-> api
```

- The **API** is the door for programs.
- The **key** opens that door. It is a long row of letters and digits. Whoever has it can spend your credit, so do not give it to anyone.
- A paid membership in the app is **not** the same as a key. The two are usually paid for separately.

## 🌍 Four to pick from, others by hand 📌

<img src="../assets/settings.en.svg" alt="Sketch of the settings page: pick a model, paste the key, press test connection, and she says it works" width="100%">

<sub>A sketch, not a real screenshot. The settings page is not built yet.</sub>

| Ready to pick | From |
| --- | --- |
| DeepSeek | China |
| Qwen | China |
| Claude | United States |
| GPT | United States |

Two from China and two from the United States, so that she is easy to use in either place. For small talk, each company's most basic model is enough.

Any other company works too if you fill in three things:

| Field | In plain words |
| --- | --- |
| Address | Where to find this company's AI |
| Key | What opens the door |
| Model name | Which of the company's AIs you want |

<details>
<summary>🔧 Technical note: why three fields are enough</summary>

Many companies' APIs understand the same format, known as "OpenAI-compatible", so the program has to learn only one "language". [DeepSeek](https://api-docs.deepseek.com/) and [Qwen](https://help.aliyun.com/en/model-studio/compatibility-of-openai-with-dashscope) both offer it.

Claude offers it too, but its [official page](https://platform.claude.com/docs/en/cli-sdks-libraries/libraries/openai-sdk) says it is mainly meant for testing and comparing, and not as a long-term solution. Claude may therefore need a small connection of its own. For you nothing changes: pick it and paste the key. (Checked in December 2026)
</details>

## 🔋 What works without a key 📌

| | Without a key | With a key |
| --- | :-: | :-: |
| Standing on the desktop, being dragged | ✅ works today | ✅ works today |
| Movements and expressions | ✅ works today | ✅ works today |
| Reminders on time | 📌 ready-made lines | 📌 different words each time |
| Typed chat | — | 📌 |
| Telling her to learn a new skill | — | 📌 |

So a new user downloads the app, double-clicks it, and she is there. The key can wait until you want to chat.

## 👣 What the first start will be like 📌

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    open["🖱️ Double-click"] --> see["👻 She appears and says hello"]
    see --> want{"Do you want<br>to chat with her?"}
    want -- "not now" --> fine["Reminders and movements<br>work anyway"]
    want -- "yes" --> pick["Pick a model"]
    pick --> guide["Follow the guide to get a key,<br>paste it in"]
    guide --> test["Press “test connection”"]
    test --> r{"Did it work?"}
    r -- "yes" --> chat["💬 Start chatting"]
    r -- "no" --> why["She says why in plain words, such as<br>“the key is one letter short”"]
    why --> guide
```

- **I will write the guides myself**, one for each of the four companies. They come shortly before the release, because prices and free credits change often and early guides would be out of date. Each one will show when it was last updated.
- **I will not offer a shared key.** One person would pay for everybody, and it would be easy to misuse.
- **Your key stays on your own PC.** It never goes into the repository or into a chat.
