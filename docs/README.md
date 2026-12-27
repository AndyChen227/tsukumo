<p align="right"><a href="README.zh.md"><img src="assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../README.md) › 📘 Docs</sub>

# 📘 Docs

These pages explain what Tsukumo is, how it was made step by step, and how each feature works. They are written for a reader who knows only a little about computer science. Every special word is explained where it first appears, and again in the glossary.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    p1["🗺️ 1 · Plan"] --> p2["🧩 2 · Structure"]
    p2 --> p3["📓 3 · Journal"]
    p3 --> p4["⚙️ 4 · Features"]
    p4 --> p5["🎭 5 · Characters"]
    p6["📖 6 · Glossary"] -.- p2
    p6 -.- p3
    p6 -.- p4
    p1 --> p7["🌱 7 · Platform idea<br>what comes later"]
```

| | Page | The question it answers |
| :-: | --- | --- |
| 🗺️ | [1 · Project plan](plan.md) | What should this become, in which stages, and why in that order? |
| 🧩 | [2 · How the parts fit together](architecture.md) | Which parts exist, and how do they work together? |
| 📓 | [3 · Journal](journal/README.md) | How was each step made? What went wrong, and how was it fixed? |
| ⚙️ | [4 · Features, one by one](features/README.md) | What does each feature do, how does it work, and where is its code? |
| 🎭 | [5 · Character folders](character-format.md) | How is a character stored, and how do I add my own? |
| 📖 | [6 · Glossary](glossary.md) | What does this word mean? |
| 🌱 | [7 · The platform idea](platform/README.md) | How will others add skills, characters and hardware? |

## 🧭 Where to start

| If you … | Read |
| --- | --- |
| have two minutes | The [home page](../README.md), then the [plan](plan.md) |
| want the story of how it was made | The [journal](journal/README.md), from step 1 |
| want to understand the code | [How the parts fit together](architecture.md), then the [features](features/README.md) |
| want to try it or add a character | [The program](../unity/README.md) and [character folders](character-format.md) |
| want to know what it will become | [The platform idea](platform/README.md) |
| meet a word you do not know | The [glossary](glossary.md) |

## ✍️ How these pages stay true

- **A step is only finished when its pages are written.** After I accept a step, its journal chapter and feature pages are written before the next step begins.
- **Only what happened.** The journal is written from the records of each step, the commit history and the code. Features that are not built are described as plans.
- **Real pictures.** Screenshots come from the running app with the sample characters. When a picture shows a fault that was reproduced on purpose, its caption says so.
- **Two languages.** Every page exists in English and Chinese. The button at the top right switches.

## 🎨 About the pictures

| Kind | Made with | Where |
| --- | --- | --- |
| Flow charts and structure diagrams | [Mermaid](https://mermaid.js.org/), written as text inside the pages. GitHub draws them | In each page |
| Drawings with the little spirit | [`assets/draw.py`](assets/draw.py) and [`assets/draw_platform.py`](assets/draw_platform.py), two small Python scripts | [`assets/`](assets) |
| Screenshots and comparisons | The app itself | [`assets/`](assets) |

`draw.py` also counts the boxes in the [plan](plan.md) for the progress picture. After ticking a box in both languages, run `python docs/assets/draw.py`.
