<p align="right"><a href="README.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › 🌱 7 · The platform idea</sub>

# 🌱 7 · The platform idea

> **In one sentence: a desktop companion that anyone can extend in plain words.**

I build only her and a few examples. The people who use her add everything else, without programming and without installing a pile of other software.

<img src="../assets/platform.en.svg" alt="Three kinds of things can be added to her: a look is one folder, a skill is a few plain sentences, hardware sends messages" width="100%">

> 🚧 **These pages describe plans, not finished features.** Every item carries a mark:
> ✅ works today · 📌 decided, not built yet · 💭 still an idea, may change

## 🤔 Why a platform?

Because everyone wants a different companion, and I cannot build all of them alone.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    s["🎒 A student"] --> s1["Homework list, Pomodoro timer,<br>notes, learning words"]
    p["💊 Someone who takes<br>medicine on time"] --> p1["Medicine reminder"]
    w["💼 Someone with a job"] --> w1["Daily accounts"]
    y["🙋 You"] --> y1["Anything you think of"]
    s1 --> her["👻 The same Tsukumo"]
    p1 --> her
    w1 --> her
    y1 --> her
```

So I ask the same question about every design decision:

> 🔎 **Can an ordinary person do this without installing anything else?** If not, the design has to change.

## 📱 Think of her as a phone

| A phone | Tsukumo | Made by |
| --- | --- | --- |
| The phone's system | **The core**: shows her, chats, keeps time, takes notes | Me |
| The few apps that come with it | **Examples**: water and medicine reminders, homework list, daily accounts | Me |
| All other apps | **Skills**: Pomodoro timer, learning words … | Anyone |
| Phone cases and themes | **Characters**: looks, outfits, personality | Anyone |
| The app store | **Workshops**: download what others made | All of us |

People who make apps do not change the phone's system. In the same way, people who add skills do not change my code.

## 🧩 Looks and skills are completely separate 📌

This is the most important design rule: **a character does not know which skills exist, and a skill does not know which character is on the screen.**

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    subgraph look["🎭 Looks: who she is"]
        c1["Character A"]
        c2["Character C"]
        c3["Your character"]
    end
    core["👻 The core<br>connects both sides"]
    subgraph can["🧰 Skills: what she can do"]
        f1["Medicine reminder"]
        f2["Homework list"]
        f3["Your skill"]
    end
    c1 --- core
    c2 --- core
    c3 --- core
    core --- f1
    core --- f2
    core --- f3
```

- Change the character, and reminders and accounts still work.
- Add a skill, and every character has it.

## 🧭 What would you like to do?

| I want to … | What I need to be able to do | Page |
| --- | --- | --- |
| 🧰 teach her something new | Type | [Adding a skill](skills.md) |
| 🎭 use my own character | Copy files | [Checklist for a new character](new-character.md) |
| 🔑 chat with her | Copy and paste | [AI models and keys](ai-models.md) |
| 🥤 connect hardware I made | A little electronics and programming | [Connecting hardware](hardware.md) |
| 🛍️ use what others have made | Click | [Workshops](workshop.md) |

## 🛤️ What comes first, what comes later

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    v1["🧍 Version 1<br>She is on the desktop: moves, chats,<br>speaks first, changes character"]:::now
    v1 --> v2["🧰 Version 2: skills<br>Add a text file,<br>and she can do one more thing"]:::plan
    v2 --> v3["🗣️ Version 3: just tell her<br>She writes the text file herself"]:::plan
    v3 --> h1["🤫 Highlight 1<br>Knowing when to speak"]:::plan
    h1 --> h2["🥤 Highlight 2<br>A smart coaster I build myself"]:::plan
    h2 --> rel["🎁 Release<br>Download, double-click, done"]:::plan
    rel --> shop["🛍️ Workshops<br>Share skills and hardware"]:::plan
    classDef now fill:#fff3bf,stroke:#f08c00,color:#1b1b1b
    classDef plan fill:#ffffff,stroke:#868e96,color:#495057,stroke-dasharray: 5 4
```

Yellow is being built now, dashed is later. The list with tick boxes is in the [project plan](../plan.md).

**My own examples use the same skill system.** If it does not feel right to me, I should not hand it to others.

## 💭 Not settled yet

| Question | My thinking so far |
| --- | --- |
| Should every character say a reminder in the same way? | A skill only says what to do. The tone comes from the character, so a proud one and a gentle one say it differently |
| How do I know what a downloaded skill will do? | Each skill states what it uses, for example "keeps time, takes notes" |
| What if she writes a skill wrongly? | She first repeats it in plain words, and it starts only after I say yes |
| Without an AI, who understands "every evening at 9"? | The time goes into a fixed field that the program can read by itself. Only the parts that need understanding go to the AI |
