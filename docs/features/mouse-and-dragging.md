<p align="right"><a href="mouse-and-dragging.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [⚙️ Features](README.md) › 🖱️ Mouse and dragging</sub>

# 🖱️ Mouse and dragging

## 👀 What it does

- Press the mouse button on her body and move: she follows the mouse.
- Click beside her body, even very close to it: the click reaches the app behind her, as if she were not there.

The window is still a rectangle. The empty parts of that rectangle simply do not catch the mouse.

## 🧠 How it works

### A silhouette to look things up in

The app has to know, at any moment, whether the mouse is on her body. It keeps a small black and white picture of her shape for that, a **silhouette**. Programmers also call it a **mask**.

<img src="../assets/compare-silhouette.png" alt="Left: sample character A in the app window. Right: the same shape as a white silhouette on black" width="70%">

<sub>Left: what you see. Right: what the app looks at, saved from the running app and enlarged. White means "body". The pale shapes at the left edge belong to the test background behind her.</sub>

The silhouette is made from the picture that was just drawn. It stores only alpha, which is the "how solid" value of every pixel. It is half as wide and half as tall as the window, 119 × 238 on my screen, because that is precise enough for a mouse.

The picture lives in the graphics card's memory, and the code that reads the mouse cannot look there directly. So the app asks for a copy. The copy arrives a moment later, and the app does not wait for it. Only one request is on its way at a time.

### What happens in every frame

A **frame** is one picture of the animation. The app draws 60 of them per second.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["Ask Windows where<br>the mouse is"] --> b{"Inside the<br>window?"}
    b -- "no" --> off["Not on her"]
    b -- "yes" --> c["Look up that spot<br>in the silhouette"]
    c --> d{"At least 40<br>of 255?"}
    d -- "no" --> off
    d -- "yes" --> on["On her"]
    off --> t["Window lets the<br>mouse pass through"]
    on --> s["Window catches<br>the mouse"]
```

The number 40 of 255 is about 16%. The very faint pixels at the soft edge of her outline do not count as body.

"Lets the mouse pass through" is a switch that every window has, called `WS_EX_TRANSPARENT`. The app flips it whenever the answer changes.

### Dragging

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    idle(["Standing"]) -- "button goes down<br>on her body" --> drag(["Being dragged"])
    drag -- "button released" --> idle
    drag -- "every frame: window =<br>mouse − grab point" --> drag
```

When the drag begins, the app remembers the **grab point**: the distance from the window's corner to the mouse. While the button stays down, the window is moved so that this distance stays the same. That is why she does not jump when you pick her up.

Three details:

- A window that lets the mouse pass through is not told about mouse buttons at all. So the app asks Windows directly whether the button is down.
- If the two mouse buttons are swapped in Windows' settings, for left-handed use, the app follows that setting.
- A drag only starts if her window is really the one in front at that spot. If another window covers her there, the click belongs to that window.

## ⚠️ Limits

- The silhouette is always a moment old, because the copy takes time to arrive. While she stands, she moves less than a pixel per frame, so this makes no difference. In a stretch her hands move fast, and the silhouette is a few pixels behind the picture.
- It is accurate to two screen pixels, because it is half the window's size.
- This page is about the main mouse button only. For the other one, see [Right-click menu](right-click-menu.md).

## 📂 Where the code is

| File | Part | What it does |
| --- | --- | --- |
| [`DesktopPresent.shader`](../../unity/Assets/Tsukumo/Desktop/Shaders/DesktopPresent.shader) | Pass `Mask` | Draws the silhouette |
| [`DesktopCompanion.cs`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | `Present`, `ReadMask` | Ask for the copy, and keep it when it arrives |
| | `IsOnBody` | Looks up the spot under the mouse |
| | `Update` | The decisions in the two diagrams above |
| [`NativeWindow.cs`](../../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) | `TryGetCursor`, `PrimaryButtonDown` | Ask Windows about the mouse |
| | `SetClickThrough` | Flips the switch |
| | `IsFrontAt` | Checks that her window is in front at a spot |
