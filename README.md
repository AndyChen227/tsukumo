<!-- Home page: what Tsukumo is and where it stands -->

<p align="right"><a href="README.zh.md"><img src="docs/assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<div align="center">

# 👻 Tsukumo

**A little spirit living in your PC. She stands on your desktop, on top of your other windows.**<br>
One day she will chat, tease, remind you and cheer you on. I am building her one tested step at a time.

<img src="docs/assets/desktop.png" alt="Two screenshots of the app: sample character A and sample character C standing in front of a plain test background, with no window frame around them" width="85%">

[📘 Docs](docs/README.md) &nbsp;·&nbsp; [💻 Program](unity/README.md) &nbsp;·&nbsp; [🎭 Characters](characters/README.md) &nbsp;·&nbsp; [🗺️ Plan](docs/plan.md)

</div>

<sub>The name comes from *tsukumogami* (付喪神): in Japanese folklore, old objects that wake up with a spirit of their own. The pictures are real screenshots of the app in front of a plain test background. The two sample characters were made by pixiv's VRoid Project.</sub>

## 🚦 Where it stands

<img src="docs/assets/progress.en.svg" alt="Progress road with five stops, counted from the project plan" width="100%">

| | Part | Today |
| :-: | --- | --- |
| ✅ | 🪟 Standing on the desktop | See-through window, always on top, draggable, clicks beside the body reach the app behind. Tested on two screens with different scaling |
| ✅ | 🎭 Sample characters | Two characters are included and load when the app starts. Switching while it runs is not built yet |
| ✅ | 💃 Movements and expressions | She breathes, blinks, stands like a person and knows eleven movements. Seven expressions change her face and her body together. A right-click on her opens a menu |
| ⏳ | 💬 Chat and speaking up by herself | Not built yet |
| ⏳ | ⏰ Reminders and homework list | Planned |

## 🧭 The whole idea in one picture

Green boxes work today. Dashed boxes are planned. [The plan](docs/plan.md) explains the order.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    subgraph today["✅ Works today"]
        direction TB
        t1["📁 A character folder"]:::done --> t2["🎭 The app loads her<br>when it starts"]:::done
        t2 --> t3["🪟 A see-through window<br>shows only her"]:::done
        t3 --> t4["🖱️ She stays on top<br>and can be dragged"]:::done
        t4 --> t5["💃 She moves, blinks and<br>changes her expression"]:::done
    end
    subgraph later["⏳ Planned, in this order"]
        direction TB
        p2["💬 I type, she answers"]:::plan --> p3["⏰ Reminders and<br>a homework list"]:::plan
        p3 --> p4["🤫 She knows when to speak"]:::plan
        p4 --> p5["🥤 Hardware,<br>for example a coaster"]:::plan
    end
    today -- "next" --> later
    classDef done fill:#d3f9d8,stroke:#2f9e44,color:#1b1b1b
    classDef plan fill:#ffffff,stroke:#868e96,color:#495057,stroke-dasharray: 5 4
```

## 🪟 The interesting part so far

<img src="docs/assets/window.en.svg" alt="Four steps: an ordinary window, frame removed, background see-through, clicks beside the body reach the app behind" width="100%">

- 🖱️ **She only reacts where she is solid.** The program checks the picture under the mouse, so even a click between her legs goes to the app behind her. [How](docs/features/mouse-and-dragging.md)
- 🪜 **Smooth edges without losing transparency.** The usual smoothing erases the see-through information, so the picture is drawn three times larger and averaged down. [How](docs/features/smooth-edges.md)
- 🖥️ **Two screens, one size.** Windows resizes her when she moves to a screen with other scaling; the program puts her back. [How](docs/features/position-and-screens.md)
- 💃 **Movements are worked out, not recorded.** Breathing, blinking and every movement are computed by code in every frame, so they work for any human-shaped model. [How](docs/features/movements.md)
- 🔌 **Made to be built on.** A new movement, or a model that makes expressions in another way, takes only one small piece of your own code. [Where](docs/architecture.md#-places-made-for-adding-things)

→ [Every feature explained](docs/features/README.md)

## 📚 Read the whole story

The docs are written so that someone with only a first idea of computer science can follow them.

| | Page | What you will find |
| :-: | --- | --- |
| 🗺️ | [1 · Project plan](docs/plan.md) | What she should become, the five stages, and why they come in this order |
| 🧩 | [2 · How the parts fit together](docs/architecture.md) | The parts of the program and how they cooperate, in diagrams |
| 📓 | [3 · Journal](docs/journal/README.md) | Each finished step: goal, what was done, problems, solutions, what I learned |
| ⚙️ | [4 · Features, one by one](docs/features/README.md) | What each feature does, how it works, and where its code is |
| 🎭 | [5 · Character folders](docs/character-format.md) | How a character is stored, and how to add your own |
| 📖 | [6 · Glossary](docs/glossary.md) | Every special word, in plain language |

## 🗂️ What is in this repository

| <a href="docs/README.md"><img src="docs/assets/folder-docs.svg" alt="docs" width="150"></a> | <a href="unity/README.md"><img src="docs/assets/folder-unity.svg" alt="unity" width="150"></a> | <a href="characters/README.md"><img src="docs/assets/folder-characters.svg" alt="characters" width="150"></a> |
| :-: | :-: | :-: |
| **[`docs/`](docs/README.md)** | **[`unity/`](unity/README.md)** | **[`characters/`](characters/README.md)** |
| The plan, the journal, every feature explained, the glossary | The program itself, and how to open it | Two sample characters and their terms of use |

## 🤝 Built with AI, directed by me

I build this together with Claude, an AI assistant. Claude wrote the code so far, and the commits say so. What I do is decide, test and accept:

- 🎯 **What she is:** a proud but caring companion, text only at first, who stands on the desktop instead of living in a chat window.
- 🧪 **When a step is finished:** I try every step on my own PC, and the next one starts only after I accept it.
- 👗 **How characters work:** one folder per character, with outfits you name freely instead of fixed categories.
- 📓 **Nothing hidden:** the [journal](docs/journal/README.md) also tells what went wrong at each step, and a step is only finished when its pages are written.

---

<sub>Code and documentation: [MIT License](LICENSE). The two sample character models are **not** covered by it. They belong to pixiv Inc. and are used under [pixiv's own terms](characters/NOTICE.md).</sub>
