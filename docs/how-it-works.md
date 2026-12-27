<p align="right"><a href="how-it-works.zh.md"><img src="assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../README.md) › [📘 Docs](README.md) › 🪟 How the transparent window works</sub>

# 🪟 How the transparent window works

The character is still inside an ordinary Windows window. The program removes the frame, makes the empty part see-through, and lets the mouse pass through it.

<img src="assets/window.en.svg" alt="Four steps: an ordinary window, frame removed, background see-through, clicks beside the body reach the app behind" width="100%">

## 👣 Six steps

| | Step | How | Technical name |
| :-: | --- | --- | --- |
| 1 | Remove the frame | Switch the window to a style with no title bar or border | `SetWindowLongPtr`, `WS_POPUP` |
| 2 | See-through background | Every pixel has an opacity value, called alpha. The background gets 0 and the body gets 1, and Windows blends the window with what is behind it | `DwmExtendFrameIntoClientArea` |
| 3 | Stay on top | Mark the window as topmost, and mark it again if the mark is lost | `HWND_TOPMOST` |
| 4 | Is the mouse on the body? | Shrink the picture to a small silhouette that holds only alpha, and look up the pixel under the mouse. Even the gap between the legs counts as empty | `AsyncGPUReadback` |
| 5 | Let clicks through | Turn on the window's "ignore the mouse" switch when the mouse is off the body, and turn it off when it is on the body | `WS_EX_TRANSPARENT` |
| 6 | Drag | Remember the distance between mouse and window when the button goes down, and keep it until the button is released | `GetCursorPos`, `SetWindowPos` |

Step 4 does not make the program wait. The silhouette arrives from the graphics card a little later, so the check may use a picture that is slightly old.

## 🧗 What was difficult

- 👻 **Transparency got lost.** Unity's default way of showing a window (the flip-model swapchain) and the render pipeline's post-processing, including its anti-aliasing, both discard alpha. Both are turned off.
- 🪜 **Jagged edges.** Without anti-aliasing the outline is rough, so the picture is drawn three times larger in each direction and averaged down.
- ⚪ **White or black halos.** Colours at half-transparent edges must be multiplied by alpha before Windows blends them (premultiplied alpha).
- 🖥️ **Two screens with different scaling.** Windows resizes the window when it moves to the other screen. The program compares the size every frame and puts it back.

## 📂 Where the code is

In [`unity/Assets/Tsukumo/`](../unity/Assets/Tsukumo):

| File | Job |
| --- | --- |
| [`Desktop/DesktopCompanion.cs`](../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | The behaviour: size, position, silhouette, dragging. Start reading at `Update()` near the end |
| [`Desktop/NativeWindow.cs`](../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) | Every call to Windows |
| [`Desktop/Shaders/DesktopPresent.shader`](../unity/Assets/Tsukumo/Desktop/Shaders/DesktopPresent.shader) | Averages the large picture, fixes the edge colours, makes the silhouette |
| [`Characters/CharacterLoader.cs`](../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | Loads a character folder and points the camera at the character |
| [`Editor/DesktopBuilder.cs`](../unity/Assets/Tsukumo/Editor/DesktopBuilder.cs) | The menu item that builds the Windows app |

Transparent windows are a common technique for desktop characters; this project did not invent them.
