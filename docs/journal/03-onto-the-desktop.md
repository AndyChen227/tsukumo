<p align="right"><a href="03-onto-the-desktop.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [📓 Journal](README.md) › 🪟 Step 3</sub>

# 🪟 Step 3 · Onto the desktop

<sub>Dec 26, 2026 · [← Step 2](02-character-in-unity.md) · Next: [Step 4 · Public repository and sample characters →](04-public-repo-and-samples.md)</sub>

| 🧑 I decided and checked | 🤖 Claude did |
| --- | --- |
| Confirmed what "finished" means before work began. Tried her on my own desktop and accepted her. Asked for a smaller size and a shortcut | Wrote about 460 lines in four files, built the app, tested it on two screens and on backgrounds of several colours |

## 🎯 Goal

Until now she could only be seen inside Unity. After this step she stands on the Windows desktop like a real desktop character.

**Finished when** all five are true:

| | |
| :-: | --- |
| 1 | Only she is visible. No window frame, no background |
| 2 | She stays on top of other windows |
| 3 | I can drag her anywhere with the mouse |
| 4 | A click beside her body reaches the app behind her |
| 5 | She starts by double-clicking one file. Unity does not have to be open |

**Not in this step:** moving, blinking, talking. This was also the least certain step of the whole plan, which is why it came so early.

## 🔨 What was done

She is still inside an ordinary Windows window. Three things were changed about that window.

<img src="../assets/window.en.svg" alt="Four steps: an ordinary window, frame removed, background see-through, clicks beside the body reach the app behind" width="100%">

| | What | In plain words | More |
| :-: | --- | --- | --- |
| 1 | Remove the frame | Switch the window to a kind without title bar and border | [Transparent window](../features/transparent-window.md) |
| 2 | See-through background | Every pixel says how solid it is. Windows blends the window with what is behind it | [Transparent window](../features/transparent-window.md) |
| 3 | Stay on top | Mark the window as "always on top" and repair the mark when it gets lost | [Where she stands](../features/position-and-screens.md) |
| 4 | Find the body | After every picture, keep a small silhouette and look up the spot under the mouse | [Mouse and dragging](../features/mouse-and-dragging.md) |
| 5 | Let clicks through | Flip the window's "ignore the mouse" switch, depending on that spot | [Mouse and dragging](../features/mouse-and-dragging.md) |
| 6 | Drag | Remember the distance between mouse and window, and keep it until the button is released | [Mouse and dragging](../features/mouse-and-dragging.md) |

Then the project was turned into an app and tried: on white, black, green and blue backgrounds, and on my second screen.

<img src="../assets/desktop.png" alt="Sample character A and sample character C, each standing in front of a plain test background with no window frame" width="80%">

<sub>The finished window code, shown here with the two sample characters from step 4.</sub>

## 🧱 Problems, and 🔧 how they were solved

| | Problem | Solution |
| :-: | --- | --- |
| 1 | **Transparency gets lost on the way.** Two parts of Unity throw away the "how solid" value of the pixels: the usual way of handing pictures to Windows, and the effects applied after drawing, which include edge smoothing | Both were known in advance and switched off from the start. The first picture below shows what the window looks like otherwise |
| 2 | **Jagged edges.** With edge smoothing switched off, her outline looked like stairs | Draw the picture three times wider and taller, then average. See the second picture |
| 3 | **Light or dark fringes.** Half-solid pixels at the edge need their colour prepared in a special way before Windows blends them | The shader does that preparation, called premultiplied alpha |
| 4 | **Twice as big on the laptop screen.** My two screens use different scaling. When she was moved to the other one, Windows doubled the window | The program compares the window's size with the wanted size in every frame and puts it back |
| 5 | **A normal window flashed at the start.** For a moment the app showed a frame and title bar | The frame is now removed before Unity's start logo appears |
| 6 | **The shadow on the ground was gone.** There is no ground on a desktop | Accepted. The shading on her body stays |
| 7 | **Too big.** She was half as tall as the screen | I asked for smaller. The window is now 38% of the screen's height, her body about a third |
| 8 | **I could not find the file to start her.** My file manager hides file endings, so `Tsukumo.exe` is shown as `Tsukumo` | A shortcut on my desktop |
| 9 | **Unity was already open.** One project cannot be opened by two copies of Unity, and building needs one | The app is built in a copy of the project |

<img src="../assets/compare-alpha.png" alt="Left: a black rectangle with the character inside, in front of a desktop-like background. Right: only the character, with the background visible around her" width="80%">

<sub>Problem 1, reproduced on purpose for this page by switching the after-drawing effects back on. Left: the transparency is lost. Right: as it should be.</sub>

<img src="../assets/compare-edges.png" alt="Two enlarged views of the top of the character's hair. On the left the outline is made of hard steps, on the right the steps are softened" width="80%">

<sub>Problem 2, enlarged six times. Left: drawn at window size. Right: drawn three times larger and averaged.</sub>

One thing could not be solved: the "Made with Unity" logo at the start. The free Unity licence does not allow removing it.

## 💡 What I learned

- 🪟 A desktop character is not a special kind of program. It is a normal window with three properties changed.
- 🤝 "See-through" needs two sides to cooperate: Unity has to keep the "how solid" value of each pixel, and Windows has to use it.
- 🧪 Test on more than one background and more than one screen. A white fringe is invisible on a white background.
- 📏 I only know whether a size is right when I see it on my own desktop.
- 🙋 Transparent windows are a common technique that this project did not invent. The parts worth explaining are the silhouette check and the problems above.

## 📂 Where to look

- [`unity/Assets/Tsukumo/Desktop/`](../../unity/Assets/Tsukumo/Desktop): the three files of the window code
- Commits: `Add transparent desktop window for the companion`, `Make the desktop companion smaller by default`
- Every feature has [its own page](../features/README.md)
