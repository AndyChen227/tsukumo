<p align="right"><a href="core.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [🌱 7 · The platform idea](README.md) › 👻 How the core works</sub>

# 👻 How the core works

> **In one sentence: no feature gives her orders directly. Each one hands a request slip to the core, and the core lines them up and does them one at a time.**

> 🚧 Planned, the app does not have this part yet. ✅ works today · 📌 decided, not built yet · 💭 still an idea

## 🤔 Why a core is needed

Imagine you are chatting with her. The medicine reminder goes off, the coaster reports that you drank some water, and she was just about to make a remark of her own. Four things want the same mouth and the same body.

If every feature could give her orders directly, the four would collide. So there has to be a **front desk** in the middle:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    subgraph happen["📥 Something happens"]
        a["💬 You type a sentence"]
        b["⏰ It is time"]
        c["🥤 The coaster<br>sends a message"]
    end
    happen --> tell["👻 Core: tells the features<br>that care about it"]
    tell --> f["🧰 Feature: decides what to do<br>and writes a request slip"]
    f --> q["👻 Core: lines the slips up<br>and decides who goes first"]
    q --> out["💬 She speaks<br>💃 She moves"]
```

The core only passes messages on and keeps the line in order. It does not know what medicine is, or what accounts are.

> 🔎 **How to tell that the design is right: adding a new feature does not change a single line of the core.**

## 📝 What a request slip looks like 📌

Chat, reminders and the coaster all use the same kind of slip. Here is the one from the medicine reminder:

| Field on the slip | What the medicine reminder writes | Why the field exists |
| --- | --- | --- |
| Who hands it in | Medicine reminder | If something goes wrong, we know where to look |
| What to say | Time for your medicine | Only the meaning. The tone comes from the character |
| Which movement | Wave | One she already knows, [17 today](../features/movements.md) |
| How urgent | Must be on time | Decides the place in the line |
| When it expires | Never | A remark is pointless after a while, medicine is not |
| Does it need an answer | Yes | It is only done when you say "I took it" |

## 1️⃣ Who speaks first 📌

There are four levels. The lower number speaks first:

| | Level | Example | While it has to wait |
| :-: | --- | --- | --- |
| 1 | 🔴 Must be on time | Medicine | Waits as long as it takes, never lost |
| 2 | 🔵 Answering you | You just asked her something | Waits as long as it takes, never lost |
| 3 | 🟡 Ordinary reminder | Water, daily accounts | Waits, but only one of each kind is kept |
| 4 | ⚪ Small talk | Talking to herself, teasing | Expires after a while |

One rule stands above all of them: **nobody may interrupt a sentence halfway.** So this is what happens when the medicine reminder goes off during a chat:

```mermaid
sequenceDiagram
    actor Y as You
    participant H as 👻 She
    participant C as 📋 Core
    participant M as 💊 Medicine
    Y->>H: What a long day
    H->>Y: Starts to answer
    M->>C: Slip: must be on time
    Note over C: She is still speaking, wait
    H->>Y: Finishes the sentence
    C->>H: Next one: medicine
    H->>Y: Hold on, time for your medicine
    Y->>H: I took it
    Note over H,Y: The chat goes on
```

If the PC sleeps all afternoon and three water reminders are missed, she says it once when it wakes up, not three times in a row.

"Knowing when to speak", which comes later, belongs in this line as well. It has to be changed in one place only, and every feature learns to pick a good moment.

## 2️⃣ Where things are kept 📌

In two places. **The app is the app, and your things are your things:**

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    subgraph app["📦 App folder: replaced by every update"]
        p1["The app itself"]
        p2["Characters and example<br>skills that come with it"]
    end
    subgraph mine["🗄️ Your folder: updates leave it alone"]
        m1["⚙️ Settings"]
        m2["💬 Chat history"]
        m3["📒 A notebook for each skill<br>accounts, homework list …"]
        m4["🧰 Skills you added<br>🎭 Characters you added"]
    end
    lock["🔐 The key, encrypted,<br>in a place of its own"]
    p1 ~~~ m1
    p2 ~~~ m2
    m1 ~~~ m3
    m2 ~~~ m4
    m3 ~~~ lock
```

- **Updating the app does not lose your accounts.** To move to a new PC, copy your folder over.
- **Each skill can only open its own notebook.** The accounts skill cannot see your chats.
- **The key is not in this folder.** It is locked away separately with the encryption that Windows provides. If you give the folder to someone, the key does not go with it. On a new PC you enter it once more.
- **The chat history is kept on your PC only**, and one click deletes it. Note that when you chat with an AI, what you say is sent to the AI company you chose. Otherwise it could not answer.

## 3️⃣ How a feature asks her to do something 📌

There is one way in: hand in a slip. The core then always takes the same steps:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    s["📝 It is this slip's turn"] --> old{"Has it<br>expired?"}
    old -- "yes" --> drop["🗑️ Throw it away"]
    old -- "no" --> ai{"Can the AI find the words<br>within a few seconds?"}
    ai -- "yes" --> own["Say it in her own tone"]
    ai -- "not connected,<br>or too slow" --> line["Use a ready-made line"]
    own --> go["💬 Show the bubble<br>💃 Move at the same time"]
    line --> go
    go --> next["Next slip"]
```

"Say it in her tone" and "what if the AI cannot be reached" are solved once, in the core. No feature has to think about them again.

## 👣 Not built all at once, it grows with the features

| When | What the core gains |
| --- | --- |
| Typed chat | The one way in, and a place for settings and the key |
| Speaking first | The four levels, and small talk that expires |
| Skills | The timer, and a notebook for each skill |
| Knowing when to speak | A judgement added to the line |
| Hardware | Receiving messages from outside |

The rules of the line are easy for a computer to check by itself: hand in two slips and see whether the right one comes out first. So this is where the automatic tests begin.

## ⏸️ Left open on purpose

- **The exact format of a skill file**: decided after two or three example skills, when it is clear which fields are really needed.
- **The exact format of a hardware message**: decided when the coaster is started.
- **How to tell whether you are busy**: this is highlight 1, and it needs real data.
