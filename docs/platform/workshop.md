<p align="right"><a href="workshop.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [🌱 7 · The platform idea](README.md) › 🛍️ Workshops</sub>

# 🛍️ Workshops

> **In one sentence: once somebody has tuned a skill, everybody can download it and use it.**

> 🚧 This is the last stage, Stage 7 of the [project plan](../plan.md). ✅ works today · 📌 decided, not built yet · 💭 still an idea

## 🤔 Why workshops, if I can write a skill myself?

Writing a skill is easy. Writing a **good** one takes many rounds of tuning.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    w["📝 Write a version"] --> t["🧪 Use it for a few days"]
    t --> g{"Does it feel right?"}
    g -- "too chatty, wrong moment …" --> w
    g -- "yes" --> up["📤 Put it into the workshop"]
    up --> d["📥 Others download it<br>and skip all that work"]
```

## 🏪 Two workshops 📌

<img src="../assets/workshop.en.svg" alt="The skill workshop holds tuned skills, the hardware workshop holds building instructions" width="100%">

| | 🧰 Skill workshop | 🔧 Hardware workshop |
| --- | --- | --- |
| What is in it | Tuned skills, such as a Pomodoro timer or learning words | Hardware projects, such as a smart coaster or a pill box |
| What one entry contains | The skill's text, a description, a demonstration | Parts list, circuit diagram, chip program, step-by-step assembly, the messages it sends |
| How to use it | Click to install | Build one by following the steps, then plug it in |
| The first entries | My three [examples](skills.md#-the-three-examples-i-will-make-) | My [smart coaster](hardware.md) |

The hardware workshop comes with a wish: that more people find out how much fun building hardware is.

## 🌱 Start with the simplest version 📌

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    s1["1 · A public<br>GitHub folder<br>where people hand in work"] --> s2["2 · A workshop page<br>inside the app<br>One click installs"]
    s2 --> s3["3 · A website<br>once there are<br>enough people"]
```

The first step needs no rented server and no accounts. While nobody uses it yet, there is no reason to build a website.

## 🛡️ How it stays safe

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    sub["📤 Someone hands in work"] --> q{"Does it contain<br>program code?"}
    q -- "no, only plain sentences" --> low["🟢 Low risk<br>It can only use the five blocks"]
    q -- "yes, such as a program<br>for hardware" --> rev["🟠 A person reads<br>the code first"]
    rev --> pass{"Is it all right?"}
    pass -- "no" --> back["Goes back to be changed"]
    pass -- "yes" --> list["✅ Published"]
    low --> show["📌 States what it uses, such as<br>“keeps time, takes notes”"]
    show --> list
```

Low risk does not mean no risk. That is why you should be able to read the whole text of a skill before you install it. 💭

## 🔗 Does this change what is built now?

Yes. From the very first skill on, one question has to be asked: **can someone else use this file just as it is?** So a skill must not contain anything that exists only on my PC, such as the location of my folders.
