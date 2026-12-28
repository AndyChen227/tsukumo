<p align="right"><a href="plan.zh.md"><img src="assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../README.md) › [📘 Docs](README.md) › 🗺️ 1 · Project plan</sub>

# 🗺️ 1 · Project plan

What Tsukumo should become, in which stages it is built, and why the stages come in this order.

<img src="assets/progress.en.svg" alt="Progress road with seven stops, counted from the boxes on this page" width="100%">

## 🎯 What I want to build

An AI companion that lives on my Windows desktop. Most AI assistants sit inside a chat window that I have to open first. I want a character who is simply there: she stands on the desktop on top of my other windows, I can talk to her, and she also does things by herself.

The idea has three layers. Each layer needs the one below it, so they are built from the bottom up.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart BT
    L1["Layer 1 · The core<br>She is on the screen.<br>I type, she answers."]
    L2["Layer 2 · She feels alive<br>She moves and blinks by herself,<br>talks to herself, speaks first."]
    L3["Layer 3 · Things on top<br>Reminders, a homework list,<br>a remark about what I am doing."]
    L1 --> L2 --> L3
```

| Layer | In plain words | Examples |
| :-: | --- | --- |
| 1 | She is on the screen and I can talk to her | Standing on the desktop, typed chat |
| 2 | She does things when I am not talking to her | Blinking, stretching, talking to herself, starting a conversation |
| 3 | Useful things built on top | A reminder to drink water, a homework list, a few words when I have been searching for a long time |

**The third layer is built by everyone.** Each person wants different features, so I build only a few examples. The people who use her add the rest, in plain words and without programming. This is the heart of the project and has its own section: [🌱 The platform idea](platform/README.md).

**The first version uses text only.** She answers in a speech bubble and has no voice. This project does not copy the voices of real people, and a good voice is a project of its own, so voice is on the "later" list.

## 📏 Rules I set before any code was written

- 🌍 The repository is public under the MIT License. It holds only the program and characters that may be shared.
- 🔒 My own character stays on my PC. Her model and her renderer never enter the repository or its history.
- 🎙️ No copied voices of real people.
- 🔑 Keys and passwords are typed into the program's settings. They never go into the repository or into a chat.
- 👀 Anything that looks at what I am doing is off by default, can be paused, and keeps no records.
- 👣 One step at a time. I test it, I accept it, and only then the next step begins. New ideas go on the "later" list.

## 🛤️ The stages

`[x]` built and tested. `[ ]` not built yet. The links lead to the journal chapter of that step.

## 🧍 Stage 1: A companion on the desktop 🔨

This is version 1.

- [x] Unity project set up. → [Journal 1](journal/01-project-setup.md)
- [x] A character shown in Unity with cartoon shading. Done with my own private character. → [Journal 2](journal/02-character-in-unity.md)
- [x] Transparent window: always on top, draggable, clicks beside the body pass through. → [Journal 3](journal/03-onto-the-desktop.md)
- [x] Load and show the sample characters. → [Journal 4](journal/04-public-repo-and-samples.md)
- [x] Movements and facial expressions: blinking, breathing, stretching, changing her expression. → [Journal 5](journal/05-movements-and-expressions.md)
- [ ] Typed chat.
- [ ] She starts a conversation by herself.
- [ ] Switch between characters and outfits.

What has to come along with these steps:

- **Chat** is not tied to one AI company. DeepSeek, Qwen, Claude and GPT are ready to pick, and any other can be typed in. The settings page has a "test connection" button and explains errors in plain words. → [AI models and keys](platform/ai-models.md)
- From chat onwards, features are put together from **building blocks**, to prepare for Stage 2. → [Adding a skill](platform/skills.md)
- **Switching characters** includes a check-up: whatever is missing is replaced by a default, and she tells you. → [Checklist for a new character](platform/new-character.md)

### 🧾 Step cards

Every step that is not finished gets a card before work starts. It says three things: the goal, how I will know it is finished, and what is not part of this step. Claude builds what the card says and nothing else. The later stages are still far away, so their cards are written when they come near.

The numbers are those of the [journal](journal/README.md) chapters, so typed chat is step 6. When a step is finished, its card is marked ✅.

> 📌 I have agreed to the scope · 💭 a first draft, which I confirm again before work starts

| | Step 6: typed chat 📌 |
| --- | --- |
| 🎯 Goal | I type, and she answers in a speech bubble |
| ✅ Finished when | ① A click on her opens a box to type in, and she answers in a bubble<br>② Her tone fits her personality, and a fitting movement comes with it<br>③ On the settings page, DeepSeek, Qwen, Claude and GPT take one click each<br>④ Any other address can be typed in<br>⑤ A "test connection" button, and errors explained in plain words<br>⑥ Without a key she still moves, and answers with ready-made lines<br>⑦ It is tried for real with Claude first |
| 🚫 Not in this step | Voice<br>Speaking first<br>Adding skills in plain words |
| 👻 What the core gains | The one way in, and the place for settings and keys |

| | Step 7: she speaks first 💭 |
| --- | --- |
| 🎯 Goal | She says something by herself when I am not talking to her |
| ✅ Finished when | ① Now and then she says a line of small talk, together with a movement<br>② How often can be set, and it can be switched off<br>③ Small talk never cuts in while she answers me or is mid-sentence<br>④ Small talk that waited too long is dropped, not saved up<br>⑤ Without a key she uses the character's ready-made lines |
| 🚫 Not in this step | Judging whether I am busy (Stage 4)<br>Remarks about what I am doing<br>Reminders such as water and medicine (Stage 2) |
| 👻 What the core gains | The four levels of the line, and small talk that expires<br>The automatic tests begin here, with the rules of the line |
| 💭 Still open | Whether to note on this PC if I reacted after she spoke, for Stage 4 |

| | Step 8: switch characters and outfits 💭 |
| --- | --- |
| 🎯 Goal | Change to another character, or to another outfit, without restarting the app |
| ✅ Finished when | ① In the app I can pick another character or outfit, and she changes at once<br>② After the change, movements, expressions and chat work as before<br>③ A new character brings her own tone. A new outfit does not change it<br>④ Every change runs a check-up: a default replaces whatever is missing<br>⑤ She tells me in plain words what was replaced<br>⑥ With broken files she does not just vanish. She tells me what is wrong |
| 🚫 Not in this step | Changing clothes by herself<br>Movements that belong to one character only<br>Downloading characters from a workshop |
| 💭 Still open | Whether she remembers where she stood last time, and which character was used |

Every card has the first three rows. "What the core gains" says what [the core](platform/core.md) gets in this step, because it grows together with the features.

## 🧰 Stage 2: Skills

This is version 2. A feature is a few plain sentences written for her, called a "skill". Put it into the `skills` folder, and she can do one more thing. → [Adding a skill](platform/skills.md)

- [ ] The building blocks, and reading skill files.
- [ ] Example 1: reminders to drink water and take medicine.
- [ ] Example 2: homework list.
- [ ] Example 3: daily accounts.

## 🗣️ Stage 3: Just tell her

This is version 3. No file to write at all: say "ask me every day at 9 what I spent", and she writes the skill file herself.

- [ ] She can turn a sentence into a skill.

## 🤫 Stage 4: Knowing when to speak

Highlight 1. A desktop character that talks at the wrong moment gets switched off after a few days. The idea is to let her judge whether I am busy and whether a remark is worth making, and to measure it, for example by counting how often a remark is ignored. Every skill will use this judgement.

- [ ] Judge whether now is a good moment to talk, or whether to stay quiet.

## 🥤 Stage 5: Connected to real things

Highlight 2. A reminder by the clock does not know whether I really drank. A small piece of hardware could tell her. I build the hardware and the program on its chip with my own hands. → [Connecting hardware](platform/hardware.md)

- [ ] A local mailbox, so that other programs and hardware can send her messages.
- [ ] A smart coaster, connected by USB cable first.
- [ ] The coaster over Bluetooth.

## 🎁 Stage 6: Open-source release

An app that you download and double-click.

- [ ] A download that works without installing Unity.
- [ ] A first-time guide and a friendly interface, for people who have never done anything like this.
- [ ] A complete guide to getting a key, written by me.

## 🛍️ Stage 7: Workshops

A feature that works well takes many rounds of tuning, so people should be able to download one that somebody else has already tuned. → [Workshops](platform/workshop.md)

- [ ] Skill workshop: share and install tuned skills.
- [ ] Hardware workshop: share complete building instructions, for example for the smart coaster.

### 💭 Later, not scheduled yet

- Voice: I speak, she answers aloud.
- A few words about what I am doing, for example while I search or write homework. It would read only window titles, take no screenshots, and be off by default.
- Cheering after I hand in homework on Canvas, the website my school uses.
- Changing clothes by herself, for example into pajamas at night.
- A smart pill box: when it is opened, she knows I took my medicine.
- AI models that run on your own PC, without a key and without the internet.
- My own original character, to replace the samples.

## 🧭 Why in this order

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    setup["Unity project"]:::done --> desk["On the desktop"]:::done
    desk --> samples["Sample characters"]:::done
    desk --> move["Movements and<br>expressions"]:::done
    desk --> chat["Typed chat"]:::next
    samples --> switch["Switch characters<br>and outfits"]
    move --> first["She speaks first"]
    chat --> first
    first --> skills["Skills and<br>three examples"]
    first --> when["Knowing when<br>to speak"]
    skills --> tell["Just tell her"]
    skills --> hw["Hardware"]
    tell --> release["Release"]
    when --> release
    hw --> release
    switch --> release
    release --> shop["Workshops"]
    classDef done fill:#d3f9d8,stroke:#2f9e44,color:#1b1b1b
    classDef next fill:#fff3bf,stroke:#f08c00,color:#1b1b1b
```

Green is done, yellow is next. An arrow means "has to exist first".

1. **The least certain thing came first.** Nobody knew whether a 3D character could stand on the desktop with a see-through background on my PC. If that had failed, the whole plan would have changed, so it was tried right after the project was set up.
2. **Foundations before features.** Chat, reminders and everything else need her on the screen first.
3. **Use it myself, then open it.** My own examples are made with the skill system. Once it feels right to me, I invite others to add theirs.
4. **The highlights need the basics.** Whether she speaks at a good moment can only be judged once she can speak by herself.
5. **Hardware is late on purpose.** It is the part I want to build with my own hands, and it needs the reminders to exist.
6. **Release and workshops are last.** A release needs something worth downloading, and a workshop needs people who use it.

## 🔁 How one step is run

I work with Claude, an AI assistant. To keep the direction in my hands, every step goes around the same loop.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    say["1 · I describe<br>what I want"] --> plan["2 · Claude proposes how,<br>and how we will know<br>it is finished"]
    plan --> ok{"3 · Do I agree?"}
    ok -- "not yet" --> say
    ok -- "yes" --> build["4 · Claude builds<br>this one step"]
    build --> test["5 · I try it<br>on my own PC"]
    test --> acc{"6 · Good?"}
    acc -- "change this" --> build
    acc -- "yes" --> save["7 · Write it down,<br>save it to GitHub"]
    save --> say
```

Every step is written down in the same form before work starts, as a **step card**. This is the real one for step 3. The cards of the steps to come are [further up](#-step-cards):

| | Step 3: she stands on the desktop |
| --- | --- |
| 🎯 Goal | She leaves the Unity window and stands on my desktop |
| ✅ Finished when | I double-click the app and she appears. I can drag her. The apps beside her work as usual |
| 🚫 Not in this step | Moving, blinking, talking |

Three habits keep me from being led around by the AI:

- 💡 A new idea goes on the "later" list first. I decide whether it gets built.
- 🗣️ When I do not understand an explanation, I ask for plain words before I agree.
- ↩️ When something is still wrong after two or three tries, we go back to the last working version and I describe the need again.

The same rules are also written down for Claude, in [Before you start](../CLAUDE.md). Claude Code reads that file by itself when it works in this repository, so every new session starts from the same rules.

## ⚖️ Decisions so far

| Question | What I chose | Why | What it costs |
| --- | --- | --- | --- |
| Which tool? | **Unity**, a program for making 3D apps, instead of web technology | The cartoon renderer for my own character only runs in Unity, and Unity's tools for movement are mature | A see-through window needs extra Windows code. People who want to change the program must install Unity |
| One program or two? | **One Unity program**, with the code kept in separate parts | One thing to start, nothing to connect | A chat box is more work in Unity than on a web page |
| Character files? | **VRM** for public characters. VRM is a common file format for anime-style 3D characters | Bones and expressions have the same names in every VRM file, so one movement fits most characters | My own model is in another format and is set up separately on my PC |
| How are characters stored? | **One folder per character**, with outfits you name freely | Not every character has "summer" and "winter" clothes. Her personality stays the same whatever she wears | Each outfit is a complete model, so the files are larger |
| Voice? | **Text only** in version 1 | See above | She is quieter at first |
| A desktop pet or a platform? | **A platform**: I build the core and a few examples, others can add features | Everyone wants different features, and I cannot build them all | More care for rules and documentation |
| How do others add a feature? | **A few plain sentences**, no code | Most people cannot program and have no tools for it | The parts that need understanding use an AI, which is sometimes wrong. So being on time is guaranteed by the program itself |
| Which AI? | **Not tied to one**: DeepSeek, Qwen, Claude and GPT are ready to pick | Convenient for people in China and in the US | Each one must be tested, and the guides kept up to date |
| Looks and skills? | **Completely separate** | A new character keeps all skills, a new skill works for every character | A core in the middle has to connect the two |
| Where do the workshops start? | **A GitHub folder first**, maybe a website later | No server to rent, no accounts to manage | No ratings or comments at first |
| Sample characters? | **AvatarSample_A and C** by pixiv | They may be passed on, and I like their look better than the older free ones | They are not under MIT and need [their own notice](../characters/NOTICE.md) |
| Languages? | **English first**, Chinese one click away | Readers of both | Every page is written twice |
| AI? | **Say it openly** on the home page | It is true, and the commits show it anyway | Nothing |
