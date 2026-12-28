<p align="right"><a href="CLAUDE.zh.md"><img src="docs/assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](README.md) › 🤖 Before you start</sub>

# 🤖 Before you start: rules for Claude

I build this project together with Claude, an AI assistant. Claude Code reads this file by itself whenever it works in this repository, so every new session starts from the same rules. On this page, "I" is the owner of the project and "you" is Claude.

> **In one sentence: the framework is already written down. Build the one step I gave you, inside that framework, and ask me before you add or change anything else.**

**The framework** is: the stages and their order, the step cards, the rules of the core, the three layers, and the rules on this page.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    read["📚 Read the plan, the core<br>and the structure"] --> card["🧾 Find the card of the step<br>I gave you"]
    card --> yes{"Have I agreed<br>to this card?"}
    yes -- "not yet" --> say["🗣️ Tell me what you will build<br>and wait for my yes"]
    say --> yes
    yes -- "yes" --> build["🔨 Build this one step"]
    build --> gap{"Does it need something<br>not in the framework?"}
    gap -- "yes" --> stop["✋ Stop and ask me"]
    stop --> build
    gap -- "no" --> test["🧪 Test it, and tell me<br>what you could not test"]
    test --> acc["🙋 I try it on my PC<br>and accept it"]
    acc --> pages["📝 Write the pages<br>in both languages"]
    pages --> up["⬆️ Show me what will be uploaded<br>and wait for my yes"]
```

## 📚 Read these first

| Page | What you find there |
| --- | --- |
| [Project plan](docs/plan.md) | The stages, which step is next, and the [card](docs/plan.md#-step-cards) of each coming step |
| [How the core works](docs/platform/core.md) | The rules every feature follows: request slips, who speaks first, where things are kept |
| [How the parts fit together](docs/architecture.md) | The parts of the program, and [who may call whom](docs/architecture.md#-three-layers-and-who-may-call-whom) |
| [The platform idea](docs/platform/README.md) | What she is meant to become, and the question every design has to pass |
| [Journal](docs/journal/README.md) | What was tried in earlier steps, and what went wrong |

Then read the code you are about to change, before you change it.

## 👣 One step at a time

1. **Work on the one step I named.** Its card is in the plan. If the step has no card, or its card is marked 💭, write the card with me first.
2. **Before any code**, tell me in plain words what you will build, how I will know it is finished, and what you will leave out. Start after my yes.
3. **Build what the card says and nothing more.** No extra feature, no extra setting, no rewrite of code the step does not need.
4. **An idea that comes up on the way** is told to me in a sentence or two. If I want to keep it, it goes on the "Later" list in the plan. It is not built now.
5. **When my request can be read in two ways**, say which reading you take before you act.
6. **After two or three failed tries** at the same problem, stop. Go back to the last working version and ask me to describe the need again.
7. **Report honestly.** Say what you tested and how, and name what only I can test. A step is finished when I have tried it and accepted it, not when the code compiles.

A small job that is not a step of the plan, such as a fix or one page, needs no card. Everything else stays the same: say what you will do, do only that, and show me before anything is uploaded.

## ✋ Stop and ask me first

| When | Why |
| --- | --- |
| The step needs something the framework does not describe | I decide how the framework grows |
| A rule marked 📌 seems wrong or is in your way | A decided rule changes only with my yes |
| You would have to settle something that is left open on purpose: the format of skill files, the format of hardware messages, how to judge whether the user is busy | These wait for real experience, see [How the core works](docs/platform/core.md) |
| You want a new package, plugin, Unity version or outside service | It changes what everyone who builds the project has to install |
| You want to change the stages, their order, a step card, or this file | These are the framework itself |
| You want to remove or rework something I have already accepted | I accepted it the way it is |
| Deleting many files, rewriting git history, force-pushing | It cannot be undone |

## 🧱 The framework in seven rules

1. **Looks and skills are separate.** A character does not know which features exist. A feature does not know which character is on the screen.
2. **One way in.** Whatever wants her to say or do something hands a request slip to the core. It never reaches for the speech bubble or for `Character` by itself. The test: a new feature needs no change in the core's code.
3. **Her body knows nothing above it.** Code in `unity/Assets/Tsukumo/Characters/` never refers to the core, to a feature or to an AI.
4. **The program keeps the promises, the AI only finds the words.** Being on time, the order of the line, saving and counting are done by code. Without a key or a connection, everything except free conversation keeps working, with ready-made lines.
5. **What belongs to the user lives in the user's folder**, outside the app folder, so an update does not lose it. Keys are kept apart, locked by Windows' own encryption. Chat history stays on the PC.
6. **Anything that looks at what the user is doing** is off by default, can be paused, and keeps no records.
7. **The platform question**: can an ordinary person do this without installing anything else? If not, the design has to change.

## 🔒 Never

- **Private things stay on my PC**: `unity/Assets/_Local/`, every folder in `characters/` except the two samples, and `unity/Builds/`. Never commit them and never use `git add -f`. Never name, describe or show my private character or her renderer in a public file, a commit message or a screenshot. Public code never refers to `_Local`.
- **Keys and passwords** never enter the repository, a chat, a log or a screenshot. I type them into the app's settings myself.
- **No copied voices** of real people.
- **Nothing is uploaded without my yes.** Before every push to GitHub, show me what will be uploaded and wait. One yes covers one upload.
- **Other people's models and files** enter the repository only when their terms allow passing them on, together with their notice. See [`characters/NOTICE.md`](characters/NOTICE.md).

## ✅ When a step is finished

1. I tried it on my PC and accepted it.
2. The [journal](docs/journal/README.md) has a chapter for it: goal, how it was done, what went wrong, how it was fixed, what was learned.
3. The feature pages, the file table in the structure page and the glossary match the code.
4. The box is ticked in both plan pages, the step's card is marked ✅, and `python docs/assets/draw.py` has redrawn the progress picture.
5. Automatic tests pass, where the step's card asks for them.
6. Every page exists in English and in Chinese, and both say the same.
7. The pages tell only what really happened. What is not built yet is written as a plan, with its mark: ✅ works today · 📌 decided, not built yet · 💭 still an idea.

## ✍️ Writing the pages

- The readers have only a first idea of computers. Use plain words, explain a special word the first time it appears, and add it to the [glossary](docs/glossary.md).
- A picture instead of a long explanation.
- Every page is a pair: `page.md` in English and `page.zh.md` in Chinese. Both start with the language button and the line that shows where the page is. Copy these from a page in the same folder.
- Every Mermaid flowchart starts with `%%{init: {"flowchart": {"wrappingWidth": 400}}}%%`. Draw from top to bottom, because wide diagrams are hard to read on GitHub.
- Screenshots come from the running program with a sample character.
- The drawings with the little spirit are made by [`docs/assets/draw.py`](docs/assets/draw.py) and [`draw_platform.py`](docs/assets/draw_platform.py). Change the script, not the picture.
- This page is a pair too. When you change it, change [`CLAUDE.zh.md`](CLAUDE.zh.md) in the same way.

## 💬 Talking with me

- Answer in Chinese, and start with the answer.
- Plain words first, then the exact technical term.
- When I do not understand an explanation, explain it again with an everyday comparison before you ask me to decide.
- I set the direction. If you see a risk, say it once in plain words, and then let me decide.

## 🧰 Good to know

| | |
| --- | --- |
| 🎮 Tool | Unity **2021.3.45f2** with URP 12, code in C#. How to open and build: [`unity/README.md`](unity/README.md) |
| 🧵 Our code | [`unity/Assets/Tsukumo/`](unity/Assets/Tsukumo), one folder for each part |
| 🎭 Characters | `characters/<name>/`, explained in [The character folder](docs/character-format.md) |
| 🪟 Testing | The see-through window works only in the built app, not inside Unity. Test the built app |
| 🌳 Commits | In English, one sentence that says what changed. Keep the `Co-Authored-By` line that says Claude helped to write it |
