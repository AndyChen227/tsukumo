<p align="right"><a href="smooth-edges.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [⚙️ Features](README.md) › 🪜 Smooth edges</sub>

# 🪜 Smooth edges

## 👀 What it does

Her outline looks smooth on any background. There are no stair steps along her hair, and no pale or dark fringe around her.

<img src="../assets/compare-edges.png" alt="Two enlarged views of the top of the character's hair. On the left the outline is made of hard steps, on the right the steps are softened" width="80%">

<sub>The top of sample character A's hair, enlarged six times. Left: drawn at window size. Right: how the app draws it.</sub>

## 🧠 How it works

### Where the steps come from

A screen is a grid of square pixels. A slanted or curved outline cannot follow the grid, so each pixel is either "her" or "not her", and the outline turns into stairs. This is called **aliasing**.

Unity has ready-made edge smoothing, but it is part of the effects that lose the window's transparency. See switch 7 on the page [Transparent window](transparent-window.md). So the app smooths the edges itself.

### Part 1: draw bigger, then average

The camera does not draw into the window. It draws into a hidden picture that is three times as wide and three times as tall. Every pixel of the window then gets the **average of 3 × 3 = 9 samples** of that big picture.

<img src="../assets/sampling.en.svg" alt="Three grids. Left: one sample per pixel gives hard steps. Middle: the same edge drawn three times larger. Right: after averaging, the pixels on the edge have in-between shades" width="100%">

Look at the pixel with the orange frame. 4 of its 9 samples are hair, so its alpha is 4 ÷ 9 ≈ 0.44, and it is drawn 44% solid.

A pixel in the middle of her body gets 9 of 9, a pixel in empty space gets 0 of 9, and pixels on the outline land somewhere in between. Those in-between values are what makes an edge look smooth. The technique is called **oversampling**, or supersampling.

On my main screen the numbers are:

| | Width × height | Pixels |
| --- | :-: | --: |
| Window | 317 × 529 | 167,693 |
| Hidden picture | 951 × 1587 | 1,509,237 |

That is nine times the drawing work. For a window this small it is affordable.

### Part 2: prepare the colour for Windows

Windows blends our picture with what is behind it like this:

**what you see = our colour + (1 − alpha) × the colour behind**

Our colour is added as it is. So Windows expects it to be **already multiplied by alpha**: a pixel that is half-solid red has to arrive as half red. This is called **premultiplied alpha**. If the colour arrives at full strength, the edge pixels come out too bright, and a pale fringe appears on dark backgrounds.

There is one more detail. The numbers a screen stores are not proportional to the amount of light. They follow a curve called **gamma**. Unity calculates with real amounts of light, and Windows blends the stored numbers. The multiplication has to happen on Windows' scale, otherwise the fringe is back in a weaker form.

So for every pixel the shader takes these steps. A **shader** is a small program that runs on the graphics card, once for every pixel.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    s1["Average<br>9 samples"] --> s2["Divide the colour<br>by alpha to get<br>the real colour"]
    s2 --> s3["Convert to the<br>screen's scale"]
    s3 --> s4["Multiply<br>by alpha"]
    s4 --> s5["Convert back, so that<br>Unity can hand it over"]
    s5 --> s6["Windows blends it"]
```

Step 2 is needed because averaging with empty samples has already darkened the colour once. The shader first undoes that and then multiplies again on the right scale.

## ⚠️ Limits

- The cost grows with the square of the factor: 2 means 4 samples, 3 means 9, 4 means 16. The factor is a setting of `DesktopCompanion` called `oversample`, from 1 to 4.
- The pictures on this page were taken by starting a test build with factor 1 and with factor 3. The app itself always uses the factor that is set in the scene.

## 📂 Where the code is

| File | Part | What it does |
| --- | --- | --- |
| [`DesktopCompanion.cs`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | `SetUpPicture` | Creates the hidden picture and points the camera at it |
| | `Present` | After every frame, runs the shader to fill the window |
| [`DesktopPresent.shader`](../../unity/Assets/Tsukumo/Desktop/Shaders/DesktopPresent.shader) | `Average` | Part 1 |
| | Pass `Present` | Part 2 |
