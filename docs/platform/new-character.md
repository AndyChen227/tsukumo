<p align="right"><a href="new-character.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [🌱 7 · The platform idea](README.md) › 🎭 Checklist for a new character</sub>

# 🎭 Checklist for a new character

> **In one sentence: all you need is one VRM model file. Everything else is a bonus.**

Read this page before you start collecting material, so that you do not end up with a pile of files that cannot be used.

> 🚧 Part of this works today, part of it is planned. ✅ works today · 📌 decided, not built yet · 💭 still an idea

## 🧾 What you need

| Material | Required? | What happens without it |
| --- | :-: | --- |
| 🧍 **One VRM model**: what she looks like | **Yes** | Nothing can be shown |
| 🪪 `character.json`: name, personality, way of speaking | Yes, later made automatically 📌 | A default personality is used 📌 |
| 💬 `lines.json`: ready-made lines | No | General lines are used 📌 |
| 👗 More outfits: one VRM each | No | She has one outfit |
| 💃 Movements of her own | No 💭 | She uses the movements everyone shares |

For now you still write `character.json` yourself. Copying the example is enough: [Character folders](../character-format.md).

## 📁 Where the files go ✅

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    root["📁 characters"] --> me["📁 your-character"]
    me --> cj["🪪 character.json<br>who she is"]
    me --> lj["💬 lines.json<br>ready-made lines"]
    me --> out["📁 outfits<br>her clothes"]
    out --> o1["📁 everyday<br>with model.vrm inside"]
    out --> o2["📁 pajamas<br>with model.vrm inside"]
    out --> o3["📁 any name you like<br>with model.vrm inside"]
```

**One folder per character** keeps things tidy, however much material there is. To share a character with a friend, zip the whole folder.

## 💃 Do I have to make movements? No

All VRM characters have **the same skeleton**, and its bones have the same names. A movement says "raise the upper arm by so many degrees", not "move the hand to this spot", so tall and short characters can use the same one.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    move["💃 A stretch<br>upper arms up, back straight"] --> std["🦴 The standard skeleton<br>in every VRM"]
    std --> a["🧍 A tall character"]
    std --> b["🧒 A short character"]
    std --> c["🎭 Your character"]
```

- This is called **retargeting**. There is also an official file format just for movements, [VRM Animation](https://vrm.dev/en/vrma/): one such file can be used with any VRM character.
- Expressions have standard names too, for example happy, angry, sad and blink.
- On characters with very unusual bodies, a movement may look wrong, for example a hand may go through the skirt. Only trying it shows.

## 🔍 Where to find a VRM

| Way | For whom | Notes |
| --- | --- | --- |
| 🎨 [VRoid Studio](https://vroid.com/en/studio) | You want an original character | Free software that works like a character editor in a game. It can export VRM |
| 🖼️ [VRoid Hub](https://hub.vroid.com/en) | You want a finished one | A website for sharing characters. Not all can be downloaded, so read the author's conditions first |
| 🧑‍🎨 Ask an artist | You know exactly what you want | Ask for the **VRM format**, and agree on the terms of use |

These **cannot be used directly**: a picture, or a model that exists only as `.fbx`, `.obj` or `.glb`. They must be converted to VRM first, which takes some skill with 3D software.

## 📜 How to read the terms of use

A VRM file and its page on VRoid Hub can both state what the author allows. Look at the line for what you want to do:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    q1{"May other people<br>use it?"} -- "no" --> no["🚫 Pick another one"]
    q1 -- "yes" --> q2{"Do you want to pass<br>the model file on?"}
    q2 -- "no, only for me" --> ok["✅ Put it into your folder"]
    q2 -- "yes" --> q3{"Is redistribution<br>allowed?"}
    q3 -- "no" --> self["🔒 Only for yourself"]
    q3 -- "yes" --> q4["✅ You may share it.<br>Name the author if asked to"]
```

| Word on the page | Meaning |
| --- | --- |
| Avatar use | Who may use this character |
| Redistribution | Whether you may pass the file on |
| Alterations | Whether you may change it |
| Commercial use | Whether you may earn money with it |
| Attribution | Whether you must name the author |

If nothing is stated, treat it as not allowed and ask the author. A new character in `characters/` is not uploaded to GitHub by default. [Here is why](../character-format.md#-a-new-character-stays-private-by-default).

## 🩺 The check-up: put it in, and she tells you what is missing 📌

Planned together with the step "switch between characters and outfits". Missing things will not cause an error or a crash. A default takes their place, and she tells you in plain words.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    put["📁 A new character is put in"] --> m{"Is there<br>a VRM model?"}
    m -- "no" --> stop["💬 “I cannot find a model file.<br>Please put it into outfits”"]
    m -- "yes" --> c{"Is everything<br>else there?"}
    c -- "yes" --> go["✅ Ready to use"]
    c -- "not quite" --> fill["🩹 Defaults fill the gaps"]
    fill --> tell["💬 “This model has no surprised face.<br>I will look calm instead”"]
    tell --> go
```
