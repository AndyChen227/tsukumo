<p align="right"><a href="README.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › 📓 3 · Journal</sub>

# 📓 3 · Journal

How the project was made, one step at a time, including what went wrong.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    s1["1 · Project set up"]:::done --> s2["2 · A character in Unity"]:::done
    s2 --> s3["3 · Onto the desktop"]:::done
    s3 --> s4["4 · Public repository,<br>sample characters"]:::done
    s4 --> s5["5 · Movements and<br>expressions"]:::done
    s5 --> s6["6 · Typed chat"]:::next
    classDef done fill:#d3f9d8,stroke:#2f9e44,color:#1b1b1b
    classDef next fill:#fff3bf,stroke:#f08c00,color:#1b1b1b
```

| | Step | Finished | What I accepted |
| :-: | --- | --- | --- |
| 1 | [🧱 Project set up](01-project-setup.md) | Dec 26, 2026 | An empty Unity project that opens without errors, and rules that keep private files off GitHub |
| 2 | [🎨 A character in Unity](02-character-in-unity.md) | Dec 26, 2026 | My character, full body, with outline and cartoon shading |
| 3 | [🪟 Onto the desktop](03-onto-the-desktop.md) | Dec 26, 2026 | She stands on the desktop: see-through, on top, draggable, clicks beside her pass through |
| 4 | [🎭 Public repository and sample characters](04-public-repo-and-samples.md) | Dec 26, 2026 | A tidy public repository in which anyone can build the app and see a character |
| 5 | [💃 Movements and expressions](05-movements-and-expressions.md) | Dec 26 to 27, 2026 | She blinks, breathes and stretches, and knows seventeen movements in which face and body change together. A right-click on her opens a menu |
| 6 | 💬 Typed chat | next | |

## ✍️ Every chapter has the same five parts

| | Part | The question it answers |
| :-: | --- | --- |
| 🎯 | Goal | What should exist at the end, and how do I know it is finished? |
| 🔨 | What was done | The work, in order |
| 🧱 | Problems | What did not work the first time |
| 🔧 | How they were solved | What fixed each problem |
| 💡 | What I learned | What I take with me to the next step |

Each chapter also says who did what. Claude, an AI assistant, wrote the code. I decided what to build, tested each step on my own PC and accepted it.

## 🔎 How these chapters were written

They are written from the conversation records of each step, the commit history and the code. A new chapter is added whenever a step is accepted. Nothing was added to make the story smoother.

Step 2 was done with my own character, who is private, so that chapter has no pictures of her. Where a picture shows a sample character instead, the caption says so.
