<p align="right"><a href="skills.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [🌱 7 · The platform idea](README.md) › 🧰 Adding a skill</sub>

# 🧰 Adding a skill

> **In one sentence: a feature is a few plain sentences written for her.** Such a text is called a **skill**.

> 🚧 Planned, for Stage 2 and Stage 3 of the [project plan](../plan.md). ✅ works today · 📌 decided, not built yet · 💭 still an idea

## 📝 What a skill looks like

```text
Name: Daily accounts
Uses: timer, asking, notebook, speaking
When: every evening at 9, or when I say "note this down"
What to do: Ask me how much I spent today and on what,
            and write it into the account book.
            At the end of the month, tell me the total.
```

Save this as a text file, put it into the `skills` folder, and she can keep your accounts. 📌

This is only a sketch. The exact format is not decided yet. 💭

## 📏 Three rules for these notes 📌

A skill is like a small note written for her that says what she should do for you. Take "remind me to drink water" as an example:

**1. It only says what to do, not how to say it.** The same note works for every character. The way of speaking comes from the character.

| The note says | Who speaks | What she says |
| --- | --- | --- |
| Remind me to drink water every two hours | 😤 A proud one | "Hey, your water is cold. Not that I was worried!" |
| Remind me to drink water every two hours | 😊 A gentle one | "Take a break and have some water." |

**2. It says at the top what it uses.** A phone app asks "May I use the camera?" in the same way. This note would say "Uses: timer, speaking". When you download a note from someone else, one look tells you what it will do.

**3. If she wrote it herself, she reads it to you first.** She asks: "I will call you every two hours, right?" It starts only after you say yes, so a misunderstanding does not turn into wrong reminders.

## 🪜 Three steps, pick the one that suits you 📌

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart BT
    a["🗣️ Step 1 · Tell her<br>“Ask me every day at 9 what I spent”<br>She writes the text herself"]
    b["📝 Step 2 · Write it yourself<br>Open Notepad, write a few sentences,<br>put the file into the skills folder"]
    c["🔌 Step 3 · Write a program<br>Let hardware or other software<br>send her messages"]
    a --> b --> c
```

| Step | For whom | What you need to be able to do | Planned for |
| :-: | --- | --- | --- |
| 1 | Everyone | Talk to her | Version 3 |
| 2 | People who like to try things | Type | Version 2 |
| 3 | People who program or build hardware | Program, see [Connecting hardware](hardware.md) | Highlight 2 |

Even easier: download a skill that someone else has tuned, from the [workshop](workshop.md).

## 🧱 Everything is made from five building blocks 📌

The core offers five basic abilities. A skill only puts them together.

<img src="../assets/blocks.en.svg" alt="Five building blocks: timer, notebook, speaking, asking and messages, and which of them four skills use" width="100%">

| Block | In plain words |
| --- | --- |
| ⏰ **Timer** | Wakes the skill at a certain time, or after a while |
| 📒 **Notebook** | Writes things down so that they can be looked up later |
| 💬 **Speaking** | Shows a speech bubble, changes her expression, makes her move |
| ❓ **Asking** | Asks you something and waits for the answer |
| 📬 **Messages** | Receives news from outside, for example "one sip of water" from a coaster |

There is another advantage: **a text can only use these five blocks.** It cannot do whatever it likes on your PC, as a complete program could. That makes sharing texts much safer than sharing programs.

## ⚙️ Who keeps time, who finds the words 📌

An AI is good at understanding people, but sometimes it gets things wrong. Taking medicine must not depend on "sometimes", so the work is divided:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TB
    subgraph pc["💻 The program on your PC: always on time"]
        clock["⏰ It is time"] --> must["The reminder<br>always comes"]
        note["📒 Accounts and lists"]
    end
    subgraph ai["☁️ The AI model: understanding and wording"]
        read["Understands<br>what you say"]
        word["Finds words<br>that sound like her"]
    end
    must --> q{"Can the AI<br>be reached?"}
    q -- "yes" --> word
    q -- "no" --> line["Use a ready-made line"]
    word --> say["👻 She reminds you"]
    line --> say
    read --> note
```

With or without the AI, the reminder comes.

> ⚠️ A reminder only works while the PC and the app are running. For important medicine, please set an alarm on your phone as well.

## 🎬 Example: accounts at 9 in the evening

```mermaid
sequenceDiagram
    participant T as ⏰ Timer
    participant H as 👻 She
    actor Y as You
    participant A as ☁️ AI model
    participant N as 📒 Notebook
    T->>H: It is 9
    H->>Y: What did you spend today?
    Y->>H: Lunch 12, milk tea 6
    H->>A: What does this mean?
    A-->>H: Two items: 12 and 6
    H->>N: Write them down
    H->>Y: Noted, 18 in total
```

Only understanding that one sentence needed the AI. Everything else happens on your PC.

## 🗣️ Version 3: just tell her

You write no file at all, you only say it. She writes the text and puts it into the same folder. 📌

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    say["🙋 “Ask me every day at 9<br>what I spent”"] --> write["👻 She writes the text"]
    write --> back["👻 She repeats it:<br>“Every evening at 9 I will ask you<br>and write it down. Right?”"]
    back --> ok{"Do you say yes?"}
    ok -- "no" --> say
    ok -- "yes" --> on["✅ The skill starts"]
```

The step in the middle, repeating it and waiting for your yes, is the [third rule above](#-three-rules-for-these-notes-). 📌

## 🎓 The three examples I will make 📌

| Example | Blocks it uses | Why this one |
| --- | --- | --- |
| 💧 Water and medicine reminders | Timer, speaking, asking | Useless if late, so it tests reliability best |
| ✅ Homework list | Notebook, speaking, asking | I am a student and need it myself, and she praises me when I finish |
| 💰 Daily accounts | Timer, asking, notebook | She has to understand me, so it tests the AI part best |

They are also templates: change a few words, and you have a skill of your own.
