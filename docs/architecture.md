<p align="right"><a href="architecture.zh.md"><img src="assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../README.md) › [📘 Docs](README.md) › 🧩 2 · How the parts fit together</sub>

# 🧩 2 · How the parts fit together

Which parts the program has, what each one is responsible for, and how they hand work to each other.

**In one sentence:** a small loader reads a character folder, Unity draws the character, and our window code asks Windows to show only her, without a frame or a background.

## 👷 Three workers

The program is a team of three. Most of the work is done by ready-made software. Our own code is the small part in the middle that makes them cooperate.

| Worker | What it is | Its job here |
| --- | --- | --- |
| 🎮 **Unity** | A ready-made program for making 3D apps and games, called an engine | Draws the 3D character many times per second, reads model files, and turns the project into an app you can double-click |
| 🧵 **Our own code** | 5 files, 563 lines, written in the language C# | Chooses and loads the character. Turns the window into a see-through one. Decides what the mouse does |
| 🪟 **Windows** | The operating system | Owns the window, blends it with whatever is behind it, and reports where the mouse is |

## 🗺️ Map of the parts

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TB
    folder[("📁 characters/sample-a/<br>character.json + model.vrm")]
    subgraph scene["🎬 The scene called Main, inside Unity"]
        cam["Camera"]
        loader["CharacterLoader<br>loads the character"]
        companion["DesktopCompanion<br>runs the desktop window"]
        cam --- loader
        cam --- companion
    end
    subgraph helpers["🧰 Helpers"]
        univrm["UniVRM, made by others<br>reads .vrm files"]
        shader["DesktopPresent shader<br>finishes the picture"]
        native["NativeWindow<br>talks to Windows"]
    end
    subgraph win["🪟 Windows"]
        dwm["Desktop Window Manager<br>blends all windows"]
        screen["Screen"]
    end
    folder --> loader
    loader --> univrm
    companion --> shader
    companion --> native
    native --> dwm
    dwm --> screen
```

Some words in this map:

- A **scene** is Unity's word for one "room" with everything in it. Ours holds a camera and a light. The character is put in when the app starts.
- A **camera** decides what is in the picture, just like a real one.
- A **component** is a piece of behaviour attached to something in the scene. `CharacterLoader` and `DesktopCompanion` are two components, and both are attached to the camera.
- A **shader** is a tiny program that runs on the graphics card and decides the colour of each pixel.

## 🎞️ What happens in one frame

A **frame** is one finished picture. The app makes 30 of them per second, or 60 while the mouse is on the character. Every frame travels along two paths: one to the screen, and a smaller one that tells the program where the body is.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    model["3D character<br>and light"] --> big["Big picture<br>3 times wider and taller,<br>colour and alpha"]
    big --> avg["Shader averages<br>3 x 3 pixels into one"]
    avg --> winpic["Window picture"]
    winpic --> dwm["Windows blends it with<br>what is behind"]
    dwm --> scr["Screen"]
    big --> mask["Small silhouette,<br>alpha only"]
    mask -. "arrives a moment later" .-> mem["Memory"]
    mem --> hit{"Mouse on<br>the body?"}
    hit -- "yes" --> catch["The window<br>catches the mouse"]
    hit -- "no" --> pass["Clicks go to the<br>app behind"]
```

**Alpha** is a fourth number stored with every pixel, next to red, green and blue. It says how solid the pixel is: 0 is completely see-through, 1 is completely solid. Almost every trick in this project is about keeping alpha correct on the way to the screen.

On my 2560 × 1440 screen the window picture is 317 × 529 pixels, the big picture is 951 × 1587, and the silhouette is 158 × 264.

## 🚀 What happens when the app starts

```mermaid
sequenceDiagram
    actor You
    participant App as App
    participant DC as DesktopCompanion
    participant CL as CharacterLoader
    participant Win as Windows
    You->>App: double-click
    App->>Win: open a normal window
    DC->>Win: remove the frame
    Note over App: start logo, scene loads
    CL->>CL: read character.json
    CL->>App: model in, arms down
    DC->>Win: size, see-through, on top
    App-->>DC: first silhouette
    DC->>Win: stand on the taskbar
    loop every frame
        DC->>Win: where is the mouse?
        DC->>Win: catch or pass clicks
    end
```

The same in words:

1. You double-click `Tsukumo.exe`, and Unity opens an ordinary window.
2. Before the start logo appears, `DesktopCompanion` removes the frame and moves the window to the corner where she will stand.
3. The scene loads. `CharacterLoader` reads `character.json`, loads `model.vrm`, lowers the arms and aims the camera.
4. `DesktopCompanion` sets the window's size, makes it see-through and keeps it on top.
5. When the first silhouette arrives, it moves the window so that her feet stand on the taskbar.
6. From then on, in every frame, it asks where the mouse is and whether the button is down. Then it lets the window catch the mouse or pass it on, and follows a drag.

## 📂 The files

All of our own code is in [`unity/Assets/Tsukumo/`](../unity/Assets/Tsukumo).

| File | Lines | Job | Explained in |
| --- | :-: | --- | --- |
| [`Characters/CharacterLoader.cs`](../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | 84 | Reads a character folder, loads the model, lowers the arms, aims the camera | [Loading a character](features/character-loading.md) |
| [`Desktop/DesktopCompanion.cs`](../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | 193 | The conductor: size, position, the two pictures, the mouse | [Mouse and dragging](features/mouse-and-dragging.md), [Where she stands](features/position-and-screens.md) |
| [`Desktop/NativeWindow.cs`](../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) | 141 | Every request to Windows is in this one file | [Transparent window](features/transparent-window.md) |
| [`Desktop/Shaders/DesktopPresent.shader`](../unity/Assets/Tsukumo/Desktop/Shaders/DesktopPresent.shader) | 67 | Averages the big picture, prepares edge colours, makes the silhouette | [Smooth edges](features/smooth-edges.md) |
| [`Editor/DesktopBuilder.cs`](../unity/Assets/Tsukumo/Editor/DesktopBuilder.cs) | 78 | The menu item that turns the project into an app. It runs only inside Unity, never in the finished app | [Building the app](features/building-the-app.md) |

Two pieces made by others are used as they are: [UniVRM](https://github.com/vrm-c/UniVRM) reads `.vrm` character files, and Unity's Universal Render Pipeline (URP) does the drawing.

## 🔒 What is public and what is private

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    subgraph pub["🌍 On GitHub"]
        code["Program code"]
        samples["Two sample<br>characters"]
        docs["These docs"]
    end
    subgraph priv["🔒 Only on my PC"]
        mine["My own character<br>and her renderer"]
        builds["Built apps"]
        keys["Keys and<br>passwords"]
    end
    code -. "must work without" .-> mine
```

Two rules in [`.gitignore`](../.gitignore), the list of files that git must leave alone, keep the two sides apart:

- Inside the Unity project, everything private lives in one ignored folder, `Assets/_Local/`. The public code never refers to it, so the project opens without it.
- Inside `characters/`, every folder is ignored except the two samples. A model that may not be shared cannot be uploaded by accident.

## 🔮 Parts that do not exist yet

The dashed boxes are plans from the [project plan](plan.md). Their shape may still change.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TB
    subgraph today["✅ Exists today"]
        loading["Character loading"]
        window["Desktop window"]
    end
    subgraph later["⏳ Planned, not built"]
        motion["Movements and expressions"]
        bubble["Speech bubble<br>and typed chat"]
        idle["Speaking by herself"]
        remind["Reminders and<br>homework list"]
        judge["Knowing when to speak"]
        hw["Hardware link"]
    end
    loading --> motion
    window --> bubble
    bubble --> idle
    motion --> idle
    idle --> judge
    idle --> remind
    remind --> hw
    classDef planned stroke-dasharray: 5 4
    class motion,bubble,idle,remind,judge,hw planned
```

How others will be able to add to these parts is described in [the platform idea](platform/README.md).
