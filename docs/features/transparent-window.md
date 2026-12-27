<p align="right"><a href="transparent-window.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [⚙️ Features](README.md) › 🪟 Transparent window</sub>

# 🪟 Transparent window

## 👀 What it does

You see only the character. There is no title bar, no border and no background. Around her you see whatever is behind her: the desktop, a browser, a video.

<img src="../assets/window.en.svg" alt="Four steps: an ordinary window, frame removed, background see-through, clicks beside the body reach the app behind" width="100%">

This page covers steps 2 and 3 of the drawing. Step 4 is on the page [Mouse and dragging](mouse-and-dragging.md).

## 🧠 How it works

### Three things to know first

- A **window** is a rectangle on the screen that belongs to one program. Windows normally draws a frame around it.
- A **pixel** is one dot of a picture. It stores four numbers: red, green, blue and **alpha**. Alpha says how solid the dot is, from 0 (completely see-through) to 1 (completely solid).
- Every program draws only the picture of its own window. A part of Windows called the **Desktop Window Manager**, or DWM, stacks all those pictures to make the image you see on the screen.

So the plan is simple to say: hand DWM a picture in which only the character is solid, and ask it to respect that.

### The journey of one pixel

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    wipe["The camera wipes<br>the picture clean,<br>every pixel alpha 0"] --> draw["The character is drawn,<br>her pixels get alpha 1"]
    draw --> avg["The shader averages,<br>edge pixels end up<br>in between"]
    avg --> hand["Unity hands the picture<br>to Windows,<br>alpha included"]
    hand --> dwm["DWM blends it with<br>what is behind"]
    dwm --> screen["Screen"]
```

For every pixel, DWM calculates: **what you see = our colour + (1 − alpha) × the colour behind**.

| Pixel | Alpha | What you see |
| --- | :-: | --- |
| Empty space beside her | 0 | Only what is behind |
| The middle of her jacket | 1 | Only her |
| The edge of her hair | about 0.5 | Half her, half what is behind |

### Seven switches that all have to be right

| | Switch | In plain words | Set in |
| :-: | --- | --- | --- |
| 1 | Window style `WS_POPUP` | A kind of window without title bar and border | `NativeWindow.MakeTransparent` |
| 2 | Window style `WS_EX_LAYERED` | Marks the window as a layer that may be see-through and may let the mouse pass | `NativeWindow.MakeTransparent` |
| 3 | `DwmExtendFrameIntoClientArea` with a margin of −1 | Tells DWM to use the picture's own alpha everywhere in the window | `NativeWindow.MakeTransparent` |
| 4 | Camera background with alpha 0 | Empty space starts as "nothing" | `DesktopCompanion.SetUpPicture` |
| 5 | "Preserve framebuffer alpha" on | Unity keeps alpha in the finished picture | `DesktopBuilder.ApplyPlayerSettings` |
| 6 | "Flip model swapchain" off | Explained below | `DesktopBuilder.ApplyPlayerSettings` |
| 7 | Post-processing and its edge smoothing off | Explained below | `DesktopCompanion.SetUpPicture` |

**Switch 6.** A program does not hand Windows one picture. It works with a small set of pictures called a **swapchain**: while one is shown, the next is being drawn, and then they swap. The "flip model" is a newer and faster way to swap, but for a window like ours it ignores alpha. So the older way is used.

**Switch 7.** **Post-processing** means effects that are applied to the whole picture after the character is drawn, for example edge smoothing. In the version of Unity's drawing system used here, these effects do not keep alpha. The edges are smoothed in [another way](smooth-edges.md).

When alpha is lost on the way, the window turns into a solid rectangle:

<img src="../assets/compare-alpha.png" alt="Left: a black rectangle with the character inside, in front of a desktop-like background. Right: only the character, with the background visible around her" width="80%">

<sub>Left: switch 7 turned back on, on purpose, for this picture. Right: all seven switches right.</sub>

### No flash at the start

A function called `PrepareWindow` runs before Unity's start logo appears. It removes the frame and moves the window to the corner where the character will stand, so no ordinary window flashes up.

## ⚠️ Limits

- It works on Windows only. All of this uses functions that belong to Windows.
- It works only in the built app. Inside the Unity editor this code does nothing, and the character stands in front of a plain colour.
- The "Made with Unity" logo is shown for a few seconds at the start. The free Unity licence does not allow removing it.
- Transparent windows are a common technique for desktop characters. This project did not invent them.

## 📂 Where the code is

| File | Function | What it does |
| --- | --- | --- |
| [`NativeWindow.cs`](../../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) | `FindPlayer` | Finds the app's own window |
| | `MakeTransparent` | Switches 1 to 3 |
| [`DesktopCompanion.cs`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | `PrepareWindow` | Removes the frame before the start logo |
| | `SetUpPicture` | Switches 4 and 7 |
| [`DesktopBuilder.cs`](../../unity/Assets/Tsukumo/Editor/DesktopBuilder.cs) | `ApplyPlayerSettings` | Switches 5 and 6 |
