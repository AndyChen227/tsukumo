<p align="right"><a href="plan.zh.md"><img src="assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../README.md) › [📘 Docs](README.md) › 🗺️ 1 · Project plan</sub>

# 🗺️ 1 · Project plan

What Tsukumo should become, in which stages it is built, and why the stages come in this order.

<img src="assets/progress.en.svg" alt="Progress road with five stops, counted from the boxes on this page" width="100%">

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

## ⏰ Stage 2: Everyday help

This is version 2.

- [ ] Reminders to drink water and take medicine.
- [ ] Homework list.

## 🤫 Stage 3: Knowing when to speak

Highlight 1. A desktop character that talks at the wrong moment gets switched off after a few days. The idea is to let her judge whether I am busy and whether a remark is worth making, and to measure it, for example by counting how often a remark is ignored.

- [ ] Judge whether now is a good moment to talk, or whether to stay quiet.

## 🥤 Stage 4: Connected to real things

Highlight 2. A reminder by the clock does not know whether I really drank. A small piece of hardware could tell her.

- [ ] Connect hardware, for example a coaster that senses when you drink.

## 🎁 Stage 5: Open-source release

- [ ] A download that works without installing Unity.

### 💭 Later, not scheduled yet

- Voice: I speak, she answers aloud.
- A few words about what I am doing, for example while I search or write homework.
- Cheering after I hand in homework.
- A way for other people to add their own features.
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
    first --> remind["Reminders and<br>homework list"]
    first --> when["Knowing when<br>to speak"]
    remind --> hw["Hardware"]
    when --> release["Release"]
    hw --> release
    switch --> release
    classDef done fill:#d3f9d8,stroke:#2f9e44,color:#1b1b1b
    classDef next fill:#fff3bf,stroke:#f08c00,color:#1b1b1b
```

Green is done, yellow is next. An arrow means "has to exist first".

1. **The least certain thing came first.** Nobody knew whether a 3D character could stand on the desktop with a see-through background on my PC. If that had failed, the whole plan would have changed, so it was tried right after the project was set up.
2. **Foundations before features.** Chat, reminders and everything else need her on the screen first.
3. **The highlights need the basics.** Whether she speaks at a good moment can only be judged once she can speak by herself.
4. **Hardware is late on purpose.** It is the part I want to build with my own hands, and it needs the reminders to exist.
5. **Release is last**, when there is something worth downloading.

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

Every step is written down in the same form before work starts. This is the real one for step 3:

| | Step 3: she stands on the desktop |
| --- | --- |
| 🎯 Goal | She leaves the Unity window and stands on my desktop |
| ✅ Finished when | I double-click the app and she appears. I can drag her. The apps beside her work as usual |
| 🚫 Not in this step | Moving, blinking, talking |

Three habits keep me from being led around by the AI:

- 💡 A new idea goes on the "later" list first. I decide whether it gets built.
- 🗣️ When I do not understand an explanation, I ask for plain words before I agree.
- ↩️ When something is still wrong after two or three tries, we go back to the last working version and I describe the need again.

## ⚖️ Decisions so far

| Question | What I chose | Why | What it costs |
| --- | --- | --- | --- |
| Which tool? | **Unity**, a program for making 3D apps, instead of web technology | The cartoon renderer for my own character only runs in Unity, and Unity's tools for movement are mature | A see-through window needs extra Windows code. People who want to change the program must install Unity |
| One program or two? | **One Unity program**, with the code kept in separate parts | One thing to start, nothing to connect | A chat box is more work in Unity than on a web page |
| Character files? | **VRM** for public characters. VRM is a common file format for anime-style 3D characters | Bones and expressions have the same names in every VRM file, so one movement fits most characters | My own model is in another format and is set up separately on my PC |
| How are characters stored? | **One folder per character**, with outfits you name freely | Not every character has "summer" and "winter" clothes. Her personality stays the same whatever she wears | Each outfit is a complete model, so the files are larger |
| Voice? | **Text only** in version 1 | See above | She is quieter at first |
| Sample characters? | **AvatarSample_A and C** by pixiv | They may be passed on, and I like their look better than the older free ones | They are not under MIT and need [their own notice](../characters/NOTICE.md) |
| Languages? | **English first**, Chinese one click away | Readers of both | Every page is written twice |
| AI? | **Say it openly** on the home page | It is true, and the commits show it anyway | Nothing |
