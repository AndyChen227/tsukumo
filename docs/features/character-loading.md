<p align="right"><a href="character-loading.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [⚙️ Features](README.md) › 🎭 Loading a character</sub>

# 🎭 Loading a character

## 👀 What it does

When the app starts, it reads one character folder and shows that character: arms lowered, the whole body in view. The character is not built into the app. It is read from a folder that lies beside the app, so a character can be changed without building the app again.

| How you start it | Who appears |
| --- | --- |
| Double-click `Tsukumo.exe` | `sample-a`, the default |
| `Tsukumo.exe -character sample-c` | `sample-c` |

## 🧠 How it works

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["1 · Which character?<br>the start argument, otherwise the default"] --> b["2 · Read characters/ID/character.json<br>name and default outfit"]
    b --> c["3 · Load outfits/OUTFIT/model.vrm<br>hidden for now"]
    c --> d["4 · Place the camera<br>to fit her height"]
    d --> e["5 · Bring her to life<br>arms down, breathing and blinking"]
    e --> f["6 · Show her"]
```

**1 · Which character.** A **start argument** is extra text after the program's name, such as `-character sample-c`. If there is none, the app uses the name that is set in the scene.

**2 · The description file.** `character.json` is a small text file in the **JSON** format, a common way to write down names and values. The app reads two values from it: `name` and `defaultOutfit`. The folder layout is on the page [Character folders](../character-format.md).

**3 · The model.** The model is a **VRM** file, a format for 3D characters. The package UniVRM turns it into something Unity can draw. Loading takes a moment. It runs **asynchronously**, which means the app does not freeze while it waits. There are two versions of the format, VRM 0.x and VRM 1.0. Both can be read, and the older one is converted while loading. The model stays hidden at first, so that nobody sees the next two steps happen.

**4 · The camera.** Characters differ in height. The app reads how high the head bone is, adds 0.32 metres for the top of the head and the hair, and calls that the top. Then it places the camera at half that height, at a distance of about three times that height. With a view angle of 20 degrees, the picture is then always 6% taller than that top, whatever her height. This happens while the model still stands in the pose it was loaded in, so that the height is measured correctly. The window gets some headroom on top of this, see [Where she stands](position-and-screens.md).

<img src="../assets/camera.en.svg" alt="Side view. A character on the left, a camera on the right at half her height. Dashed lines from the camera reach just above her head and just below her feet" width="100%">

**5 · Bring her to life.** Models are saved with their arms straight out to the sides. A model has a skeleton of **bones** inside, and moving a bone moves the body around it. Every VRM model has the same standard set of bones, so the app can turn both upper-arm bones down by 80 degrees, and bend elbows and fingers a little, without knowing anything else about the model. Why her arms hang exactly this way is described under [Movements](movements.md#the-relaxed-way-of-standing). That is where every frame starts. On top of it she puts her fists on her hips, see [Hands on her hips](movements.md#hands-on-her-hips).

In the same step the app gives the model a component called `Character`. From this moment she breathes and blinks, and she can be asked to play a movement, each with a face of its own. See [Movements](movements.md) and [Expressions](expressions.md).

<img src="../assets/compare-arms.png" alt="Left: sample character A with her arms straight out to the sides, cut off by the edges of the window. Right: the same character with her arms lowered" width="80%">

<sub>Left: lowering the arms switched off, on purpose, for this picture. Right: with the arms lowered. Both pictures were taken before movements were added, when the arms were turned down by only 72 degrees and still hung straight.</sub>

**6 · Show her.** Only now does the model become visible.

### One hidden trap

Unity packs into the app only what the scene refers to. A model that is read from a folder at run time is not part of the scene, and it only knows its **shader** by name. A shader is the program that colours the surfaces. If the app did not contain that shader, the character would show up in a single flat colour. So the loader holds a reference to the shader, purely to make sure it is packed.

## ⚠️ Limits

- The app reads only `name` and `defaultOutfit`. The other values in `character.json`, and the file `lines.json`, are for the chat, which is not built yet.
- Only the default outfit is loaded, and only once, at the start. Switching characters or outfits while the app runs is planned, but not built.
- If the folder or the file is missing, nothing is shown, and the reason is written to the app's log file.
- The sample characters are VRM files. Whether every VRM model from other tools looks right has not been tested.

## 📂 Where the code is

| File | Function | What it does |
| --- | --- | --- |
| [`CharacterLoader.cs`](../../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | `StartArgument` | Step 1 |
| | `CharactersFolder` | Finds the folder: beside the app, or at the top of the repository when run inside Unity |
| | `LoadAsync` | Steps 2, 3 and 6 |
| | `Frame` | Step 4 |
| | `BringToLife` | Step 5 |
