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
| 🧵 **Our own code** | 15 files, 2134 lines, written in the language C# | Chooses and loads the character. Makes her move, with a face that takes part. Turns the window into a see-through one. Decides what the mouse does |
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
        menu["CharacterMenu<br>right-click menu"]
        character["Character<br>movements and<br>expressions"]
        cam --- loader
        cam --- companion
    end
    subgraph helpers["🧰 Helpers"]
        univrm["UniVRM<br>made by others<br>reads .vrm files"]
        body["CharacterBones<br>Movements<br>Emotions<br>LooseBones<br>VrmFace"]
        shader["DesktopPresent<br>shader: finishes<br>the picture"]
        native["NativeWindow<br>NativeMenu<br>talk to Windows"]
    end
    subgraph win["🪟 Windows"]
        dwm["Desktop Window Manager<br>blends all windows"]
        screen["Screen"]
    end
    folder --> loader
    loader --> univrm
    loader --> character
    character --> body
    companion --> menu
    menu --> character
    companion --> shader
    companion --> native
    menu --> native
    native --> dwm
    dwm --> screen
```

Some words in this map:

- A **scene** is Unity's word for one "room" with everything in it. Ours holds a camera and a light. The character is put in when the app starts.
- A **camera** decides what is in the picture, just like a real one.
- A **component** is a piece of behaviour attached to something in the scene. `CharacterLoader`, `DesktopCompanion` and `CharacterMenu` are three components attached to the camera. `Character` is a component too. It is attached to the character when she is loaded, which is what the arrow from `CharacterLoader` to it means.
- A **shader** is a tiny program that runs on the graphics card and decides the colour of each pixel.
- Among the helpers, `CharacterBones` poses the bones, `Movements` holds her everyday movements, `Emotions` holds the movements that show a feeling, `LooseBones` looks after hair and skirts, and `VrmFace` looks after the face.

## 🎞️ What happens in one frame

A **frame** is one finished picture. The app makes 60 of them per second. At the start of every frame, `Character` works out her pose and her face for this moment, see [Movements](features/movements.md). Then the picture travels along two paths: one to the screen, and a smaller one that tells the program where the body is.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    pose["Work out the pose and<br>expression for this frame"] --> model["3D character<br>and light"]
    model --> big["Big picture<br>3 times wider and taller,<br>colour and alpha"]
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

On my 2560 × 1440 screen the window picture is 238 × 476 pixels, the big picture is 714 × 1428, and the silhouette is 119 × 238.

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
    CL->>App: model in, brought to life
    DC->>Win: size, see-through, on top
    App-->>DC: first silhouette
    DC->>Win: stand on the taskbar
    loop every frame
        DC->>Win: where is the mouse?
        DC->>Win: catch or pass clicks
        App->>App: her pose and expression
    end
```

The same in words:

1. You double-click `Tsukumo.exe`, and Unity opens an ordinary window.
2. Before the start logo appears, `DesktopCompanion` removes the frame and moves the window to the corner where she will stand.
3. The scene loads. `CharacterLoader` reads `character.json`, loads `model.vrm`, aims the camera, lowers her arms and gives her a `Character`. From this moment she breathes and blinks.
4. `DesktopCompanion` sets the window's size, makes it see-through and keeps it on top.
5. When the first silhouette arrives, it moves the window so that her feet stand on the taskbar.
6. From then on, in every frame, it asks where the mouse is and whether a button is down. Then it lets the window catch the mouse or pass it on, follows a drag, and opens the menu on a right-click on her body.

## 📂 The files

All of our own code is in [`unity/Assets/Tsukumo/`](../unity/Assets/Tsukumo).

| File | Lines | Job | Explained in |
| --- | :-: | --- | --- |
| [`Characters/CharacterLoader.cs`](../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | 84 | Reads a character folder, loads the model, aims the camera, brings her to life | [Loading a character](features/character-loading.md) |
| [`Characters/Character.cs`](../unity/Assets/Tsukumo/Characters/Character.cs) | 228 | The character as the rest of the app sees her: let her play a movement. Breathing, blinking, moving her weight and finding something to do happen by themselves | [Movements](features/movements.md), [Expressions](features/expressions.md) |
| [`Characters/CharacterBones.cs`](../unity/Assets/Tsukumo/Characters/CharacterBones.cs) | 411 | Poses any human-shaped model in the same way: bones turn by angles, feet stay put while the knees bend by themselves, and a hand can be put at a given place | [Movements](features/movements.md) |
| [`Characters/Movement.cs`](../unity/Assets/Tsukumo/Characters/Movement.cs) | 80 | What all movements (`Movement`) and all ways of standing (`Posture`) have in common. A movement covers the body and the face | [Movements](features/movements.md) |
| [`Characters/Movements.cs`](../unity/Assets/Tsukumo/Characters/Movements.cs) | 345 | The eleven everyday movements, and the way she stands most of the day | [Movements](features/movements.md) |
| [`Characters/Emotions.cs`](../unity/Assets/Tsukumo/Characters/Emotions.cs) | 237 | The six movements that show a feeling: happy, angry, sad, surprised, relaxed and wink | [Expressions](features/expressions.md) |
| [`Characters/Poses.cs`](../unity/Assets/Tsukumo/Characters/Poses.cs) | 40 | Ways of holding the hands that several movements share, such as a fist on the hip, hands behind the back or a hand in front of the mouth | [Movements](features/movements.md) |
| [`Characters/LooseBones.cs`](../unity/Assets/Tsukumo/Characters/LooseBones.cs) | 56 | Lets hair and skirts swing after the body | [Movements](features/movements.md) |
| [`Characters/IFace.cs`](../unity/Assets/Tsukumo/Characters/IFace.cs) | 26 | The interface for faces, and the agreed names of expressions | [Expressions](features/expressions.md) |
| [`Characters/VrmFace.cs`](../unity/Assets/Tsukumo/Characters/VrmFace.cs) | 38 | Faces of VRM models | [Expressions](features/expressions.md) |
| [`Desktop/DesktopCompanion.cs`](../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | 216 | The conductor: size, position, the two pictures, the mouse | [Mouse and dragging](features/mouse-and-dragging.md), [Where she stands](features/position-and-screens.md) |
| [`Desktop/NativeWindow.cs`](../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) | 138 | Every request to Windows about the window and the mouse | [Transparent window](features/transparent-window.md) |
| [`Desktop/CharacterMenu.cs`](../unity/Assets/Tsukumo/Desktop/CharacterMenu.cs) | 54 | Decides what is in the right-click menu | [Right-click menu](features/right-click-menu.md) |
| [`Desktop/NativeMenu.cs`](../unity/Assets/Tsukumo/Desktop/NativeMenu.cs) | 103 | Shows a Windows menu without freezing her | [Right-click menu](features/right-click-menu.md) |
| [`Desktop/Shaders/DesktopPresent.shader`](../unity/Assets/Tsukumo/Desktop/Shaders/DesktopPresent.shader) | 67 | Averages the big picture, prepares edge colours, makes the silhouette | [Smooth edges](features/smooth-edges.md) |
| [`Editor/DesktopBuilder.cs`](../unity/Assets/Tsukumo/Editor/DesktopBuilder.cs) | 78 | The menu item that turns the project into an app. It runs only inside Unity, never in the finished app | [Building the app](features/building-the-app.md) |

Two pieces made by others are used as they are: [UniVRM](https://github.com/vrm-c/UniVRM) reads `.vrm` character files, and Unity's Universal Render Pipeline (URP) does the drawing.

## 🔌 Places made for adding things

This project is open source, so the code has a few **interfaces** on purpose: agreed places to plug something in. Whoever wants to add something writes only their own small piece and changes nothing else.

| To add | You write | It plugs in with | Explained in |
| --- | --- | --- | --- |
| A new movement, such as a shrug | A `Movement` | `character.AddMovement("shrug", ...)` | [Movements](features/movements.md#-adding-a-movement-of-your-own) |
| The face in a movement | `Face` inside a `Movement` | Written in the movement, nothing else to plug in | [Expressions](features/expressions.md#-giving-a-movement-a-face) |
| Another way of standing between movements | A `Posture` | `character.Stance = ...` | [Movements](features/movements.md#-changing-the-way-she-stands) |
| A model that makes expressions in another way | An `IFace` | Handed to `Character` when the model is loaded | [Expressions](features/expressions.md#-supporting-another-kind-of-face) |
| A menu entry | One line in `CharacterMenu` | The text and what to do | [Right-click menu](features/right-click-menu.md#-adding-a-menu-entry) |
| A reaction of hers to something | No new class | `character.Play("happy")`, `character.Play("wave")` | [Movements](features/movements.md) |

The last row is the one call that makes her move. Movements that show a feeling and everyday movements are asked for in the same way. Today only the right-click menu uses it. Features to come will not make this call themselves: they hand a request slip to **the core**, which lines the slips up and makes the call for them. See [Three layers, and who may call whom](#-three-layers-and-who-may-call-whom) below.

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

## 🧱 Three layers, and who may call whom

Everything above is what exists today: she herself. Chat, reminders and all other features to come will not be wired to her directly. Between them sits **the core**. This is the skeleton of the whole program, so look at this picture before writing any new feature.

> 🚧 The second and third layer are plans. They are not in the program yet. ✅ exists today · 📌 decided, not built yet

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    subgraph top["🧰 Layer 3 · Features: decide what to do 📌"]
        chat["💬 Typed chat"]
        idle["🗣️ Speaking first"]
        skill["⏰ Reminders, homework list<br>and other skills"]
        hw["🥤 Messages from hardware"]
        chat ~~~ skill
        idle ~~~ hw
    end
    core["👻 Layer 2 · The core 📌<br>takes the slips, lines them up,<br>puts the words in her tone"]
    subgraph body["🧍 Layer 1 · She herself"]
        ch["Character ✅<br>movements and expressions"]
        win["DesktopCompanion ✅<br>desktop window and mouse"]
        bubble["💬 Speech bubble 📌"]
    end
    top -- "📝 request slips only" --> core
    core -. "📣 tells them what happened" .-> top
    core -- "character.Play(...)" --> ch
    core -- "her words" --> bubble
    classDef planned stroke-dasharray: 5 4
    classDef done fill:#d3f9d8,stroke:#2f9e44,color:#1b1b1b
    class chat,idle,skill,hw,core,bubble planned
    class ch,win done
```

| Who | May | May not |
| --- | --- | --- |
| 🧰 A feature | Hand a request slip to the core<br>Use the core's timer and notebook | Touch the speech bubble or `Character`<br>Read another feature's notebook<br>Depend on which character is shown |
| 👻 The core | Make her move with `character.Play(...)`<br>Show her words in the bubble | Know any single feature,<br>such as medicine or accounts |
| 🧍 She herself | Breathe, blink, find something to do<br>Play a movement when asked | Know about the core, features or an AI |

What this buys: a new feature needs no change in the core or in her own code, and a new character keeps every feature.

**Where things stand today:** the program has only the first layer. The right-click menu is the one place that makes her move, and it calls `character.Play` directly. Once the core exists, the menu will go through the same way in.

The core is not built all at once. It grows together with the features: typed chat brings the way in, speaking first brings the line. The rules of the line and where things are kept are on the page [How the core works](platform/core.md). What each step builds is on its [step card](plan.md#-step-cards) in the project plan.

A character folder holds looks, personality and lines only, completely separate from the features. How others will add skills, characters and hardware is described in [the platform idea](platform/README.md).
