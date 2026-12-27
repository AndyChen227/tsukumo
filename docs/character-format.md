<p align="right"><a href="character-format.zh.md"><img src="assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../README.md) › [📘 Docs](README.md) › 🎭 5 · Character folders</sub>

# 🎭 5 · Character folders

One folder is one character. This page shows what goes into such a folder, which parts the app already uses, and how to add a character of your own.

> 🚧 Today the app reads `name`, `defaultOutfit` and that outfit's `model.vrm`. Everything else on this page is prepared for features that are not built yet, and may still change.

## 🗂️ The layout

```text
characters/
  my-character/              the folder name is the character's ID
    character.json           who she is
    lines.json               ready-made lines
    outfits/
      everyday/              one folder per outfit, any name you like
        model.vrm
      pajamas/
        model.vrm
```

You choose the outfit names and how many there are. There are no fixed categories such as "summer" or "winter". That was my own wish: an outfit should be whatever I feel like making.

## 🔍 Who reads what

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    subgraph folder["📁 characters/my-character/"]
        cj["character.json<br>name, defaultOutfit"]
        cp["character.json<br>personality, tone"]
        lines["lines.json"]
        def["outfits/ the default one<br>model.vrm"]
        other["outfits/ all others<br>model.vrm"]
    end
    cj --> loader["🎭 Character loader<br>built"]:::done
    def --> loader
    cp -.-> chat["💬 Chat<br>planned"]:::plan
    lines -.-> chat
    other -.-> switch["🔀 Outfit switching<br>planned"]:::plan
    classDef done fill:#d3f9d8,stroke:#2f9e44,color:#1b1b1b
    classDef plan fill:#ffffff,stroke:#868e96,color:#495057,stroke-dasharray: 5 4
```

## 📝 `character.json`

```json
{
  "name": "Mochi",
  "personality": "Proud, but secretly caring",
  "tone": "Short sentences, a little teasing",
  "defaultOutfit": "everyday"
}
```

| Value | Meaning | Used today? |
| --- | --- | :-: |
| `name` | Her name. It is read, but not shown anywhere yet | ✅ |
| `defaultOutfit` | The outfit folder to load at the start | ✅ |
| `personality` | A short description for the chat | ⏳ |
| `tone` | How she speaks | ⏳ |

## 💬 `lines.json`

Lines she can say without asking an AI model, grouped by the moment they are for:

```json
{
  "greeting": ["Oh, you are back."],
  "idle": ["You have been staring at that for a while."]
}
```

The app does not read this file yet.

## ➕ Add your own character

> 🧾 Still looking for a model? Read the [checklist for a new character](platform/new-character.md) first: what you need, where to find it, and how to read its terms of use.

| | Step | Details |
| :-: | --- | --- |
| 1 | Get a model in the VRM format | [VRoid Studio](https://vroid.com/en/studio) is a free tool that can export one. If the model is someone else's work, read its terms of use first |
| 2 | Make the folders | `characters/my-character/outfits/everyday/`. I suggest plain lower-case letters, digits and hyphens for the names |
| 3 | Put the model in | It must be named `model.vrm` |
| 4 | Write `character.json` | Copy the example above. `defaultOutfit` must be the name of your outfit folder |
| 5 | Try it inside Unity | Select the camera in the scene, type your folder name into **Character Id**, press ▶ |
| 6 | Try it on the desktop | Build the app again, or copy your folder into the `characters` folder beside the app. Then start it with `-character my-character` |

To add an outfit, make another folder in `outfits/` with its own `model.vrm`. For now the app only loads the one named in `defaultOutfit`.

## 🔒 A new character stays private by default

Git ignores every folder in `characters/` except the two samples. A character you add is therefore **not** uploaded when you push, even if you forget about it.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    new["A new folder in characters/"] --> q{"Listed as an exception<br>in .gitignore?"}
    q -- "no, the default" --> stay["🔒 Stays on your PC"]
    q -- "yes, added on purpose" --> up["🌍 Goes to GitHub"]
```

To publish a character, you add one line for it to [`.gitignore`](../.gitignore), next to the lines for the samples. Do that only for models you are allowed to share. The reason for this rule is in [journal step 4](journal/04-public-repo-and-samples.md).

## 📂 Where to look

- [`characters/`](../characters/README.md): the two samples, as working examples
- [Loading a character](features/character-loading.md): what the app does with the folder
