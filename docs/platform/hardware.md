<p align="right"><a href="hardware.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [🌱 7 · The platform idea](README.md) › 🥤 Connecting hardware</sub>

# 🥤 Connecting hardware

> **In one sentence: hardware sends her a short message, and she knows what happened in the real world.**

A reminder by the clock does not know whether you really drank. A coaster does.

> 🚧 Planned, for Stage 5 of the [project plan](../plan.md). I build the hardware and the program on its chip with my own hands. ✅ works today · 📌 decided, not built yet · 💭 still an idea

## 🎬 The first example: a smart coaster 📌

<img src="../assets/coaster.en.svg" alt="Four steps: you drink, the coaster notices the cup is lighter, it sends a message, and she reacts" width="100%">

## 📬 The local mailbox: anyone can write to her

She will open a "mailbox" on your PC. Any program can put a short message into it, and she receives it. 📌

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["🥤 My coaster"] --> box["📬 Local mailbox"]
    b["💊 Someone's pill box"] --> box
    c["🖥️ Someone's small program"] --> box
    box --> core["👻 The core"]
    core --> s["🧰 A skill decides<br>how to react"]
    s --> out["💬 Say something<br>😊 Change her expression<br>⏰ Restart the timer"]
```

A message could look like this. The exact format is not decided yet: 💭

```json
{ "event": "drink", "amount_ml": 50 }
```

It means: "Something happened: a drink, about 50 millilitres."

- People who build hardware **do not have to learn Unity** or change my code. Sending this one message is enough.
- Any programming language will do.

## 🔧 What is inside the coaster 💭

This is a first idea and may change when I start building.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    cup["🥤 Cup"] --> load["⚖️ Weight sensor<br>feels the weight"]
    load --> amp["🔍 Amplifier<br>makes the weak signal stronger"]
    amp --> chip["🧠 STM32 chip<br>decides whether it was a drink"]
    chip -- "first by USB cable" --> pc["💻 PC"]
    chip -. "later by Bluetooth" .-> pc
```

| Word | In plain words |
| --- | --- |
| **Sensor** | A part that can "feel" weight, temperature, light and so on |
| **STM32** | A very small computer chip found in many electronic products. I have used it before |
| **USB serial** | Sending messages letter by letter over a USB cable. The simplest way, so it comes first |
| **Firmware** | The program inside the chip |

## 👥 Who does what

| Part | Who |
| --- | --- |
| Choosing parts, drawing the circuit, soldering, writing the program on the chip | Me, by hand |
| Receiving the messages on the PC | Me together with Claude |
| Deciding what a message looks like | Both of us |

When it is finished, the complete building instructions go into the [hardware workshop](workshop.md), so that anyone who wants to start with hardware can follow them.
