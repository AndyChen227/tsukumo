<p align="right"><a href="building-the-app.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [⚙️ Features](README.md) › 📦 Building the app</sub>

# 📦 Building the app

## 👀 What it does

In Unity, one menu item turns the project into an app: **Tsukumo → Build desktop app from open scene**. When it is done, a folder opens with `Tsukumo.exe` in it. That app runs by itself, and Unity does not have to be open.

## 🧠 How it works

### What "building" means

The repository holds **source files**: code as text, scenes, settings. A computer cannot start those. **Building** translates the code and packs everything into files that Windows can run.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    subgraph src["📁 In the repository"]
        code["Code"]
        scene["Scene"]
        set["Settings"]
        chars["characters/"]
    end
    code --> build{{"🔨 Build"}}
    scene --> build
    set --> build
    build --> exe
    chars -- "copied as they are" --> out
    subgraph app["📁 unity/Builds/SCENE NAME/"]
        exe["Tsukumo.exe<br>and the files it needs"]
        out["characters/"]
    end
```

### What the menu item does, in order

| | Step | Why |
| :-: | --- | --- |
| 1 | Checks that the scene's camera has the `DesktopCompanion` part | Without it, the result would be an ordinary window. A message tells you what to add |
| 2 | Offers to save the scene | A build uses the saved scene, not what is on the screen |
| 3 | Writes the settings a see-through window needs | See the table below. Nobody has to remember them |
| 4 | Lets Unity build a 64-bit Windows app | |
| 5 | Copies the character folders next to the app | Only if the scene loads characters. See below |
| 6 | Opens the folder | So the file is easy to find |

### The settings of step 3

| Setting | Value | Why |
| --- | --- | --- |
| Flip model swapchain | off | Otherwise the window loses its transparency. See [Transparent window](transparent-window.md) |
| Preserve framebuffer alpha | on | Same reason |
| Window | 317 × 529, not full screen | Only the size for the first moment. The app works out the real size when it starts |
| Resizable, full-screen switch | off | Nobody should stretch her by accident |
| Run in background | on | She must keep running while you work in another app |
| Single instance | on | Starting the app twice does not give two characters |

### Why the characters lie beside the app

The characters are **not** packed into `Tsukumo.exe`. They are copied into a folder next to it:

```text
unity/Builds/Main/
  Tsukumo.exe
  Tsukumo_Data/          what the app needs, made by Unity
  UnityPlayer.dll        Unity's own part
  characters/
    NOTICE.md            the terms of the sample models travel with them
    sample-a/
    sample-c/
```

This way a character can be added or changed without building again. A folder is copied if it contains a `character.json`.

## ⚠️ Limits

- It builds for 64-bit Windows only, and you need Unity 2021.3 to do it.
- The copy step takes **every** folder in `characters/` that has a `character.json`, also folders that are not on GitHub. Look into the `characters` folder of a build before you give that build to someone.
- The folder `unity/Builds/` is ignored by git. An app is something made from the source, so it does not belong in the repository.
- The app has no window frame, so there is no ✕ to close it. To close it, right-click on her and choose Quit, see [Right-click menu](right-click-menu.md).

## 📂 Where the code is

| File | Function | What it does |
| --- | --- | --- |
| [`DesktopBuilder.cs`](../../unity/Assets/Tsukumo/Editor/DesktopBuilder.cs) | `BuildOpenScene` | The menu item, steps 1, 2 and 6 |
| | `ApplyPlayerSettings` | Step 3 |
| | `Build` | Step 4 |
| | `CopyCharacters` | Step 5 |

How to try it yourself: [the program's page](../../unity/README.md#-try-it).
