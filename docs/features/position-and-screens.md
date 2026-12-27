<p align="right"><a href="position-and-screens.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [⚙️ Features](README.md) › 📍 Where she stands</sub>

# 📍 Where she stands

## 👀 What it does

- She starts in the bottom right corner of the main screen, with her feet on the taskbar.
- She stays above other windows, but she never takes the keyboard away from the app you are typing in.
- She keeps her size when you drag her to a screen with a different scaling.

## 🧠 How it works

### Size

Windows can tell a program how large the main screen is **without the taskbar**. This is called the **work area**.

| | Rule | On my main screen |
| --- | --- | --- |
| Work area | from Windows | 2560 × 1392 |
| View height | 28.5% of the work area's height | 397 |
| Window width | 60% of the view height | 238 |
| Window height | the view height plus 20% headroom | 476 |

The **view** is the part of the picture the camera uses for her while she stands. The three numbers are settings of `DesktopCompanion`: `heightOnScreen`, `aspect` and `headroom`. The character's body is a little smaller than the view, about a quarter of the screen's height.

### Headroom

When she [stretches](movements.md), her hands go above her head. If the window were only as tall as the view, its top edge would cut the hands off. So the window is 20% taller, upwards.

The hard part: the window gets taller, but she must not get bigger or move. The answer is to let the camera see more **only upwards**, by the same share, while the bottom and both sides stay where they are. The extra strip of window then shows exactly the space above her head, and she herself keeps her place and her size.

### Position at the start: by the body, not by the window

The window is a rectangle with empty space around the character. If the rectangle were placed on the taskbar, her feet would float a little above it.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["Put the window in the<br>bottom right corner"] --> b["Wait for the<br>first silhouette"]
    b --> c["Find the lowest and the<br>right-most body pixel"]
    c --> d["Shift the window so that<br>these two touch the lines"]
```

The two lines are the top of the taskbar, and a line 40 pixels left of the screen's right edge. The silhouette is the same one that the [mouse check](mouse-and-dragging.md) uses. This happens once, at the start. After that, the position is yours.

<img src="../assets/stand.en.svg" alt="A screen with a taskbar. The character stands on the taskbar near the right edge. A dashed box around her marks the invisible window. A measure shows 40 pixels between her body and the screen edge" width="100%">

### Always on top

Windows keeps a list of which window is in front of which. A window can be marked **topmost**, which puts it above all ordinary windows. The app sets this mark together with a second one, "do not activate". A window that is **active**, or has the focus, is the one that receives what you type. She must never be that window.

### A guard that runs in every frame

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    q{"Is the window<br>where it should be,<br>as large as it should be,<br>and still marked topmost?"}
    q -- "yes" --> n["Do nothing"]
    q -- "no" --> p["Put it back"]
```

This one check solves two problems:

- **Screens with different scaling.** My laptop screen is set to 200%, my main screen to 100%. When she crossed from one to the other, Windows doubled the window's size. The guard sets it back in the next frame.
- **Losing the top place.** If something removes the topmost mark, the guard sets it again.

## ⚠️ Limits

- The size is worked out once at the start, from the main screen. It is not worked out again on another screen. She keeps the same number of pixels, so on a screen with finer pixels she looks smaller.
- The position is not remembered. At every start she is back in the bottom right corner.
- Another window that is also marked topmost can still cover her.

## 📂 Where the code is

| File | Part | What it does |
| --- | --- | --- |
| [`NativeWindow.cs`](../../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) | `WorkArea` | Asks Windows for the screen without the taskbar |
| | `Place` | Moves and sizes the window, marks it topmost, does not activate it |
| | `Area`, `IsTopmost` | What the guard reads |
| [`DesktopCompanion.cs`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | `Start`, `StartArea` | Size and first position |
| | `LateUpdate` | Lets the camera see more upwards only, for the headroom |
| | `StandOnTaskbar` | Shifts the window by the body |
| | `Update` | The guard |
