<p align="right"><a href="05-movements-and-expressions.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [📓 Journal](README.md) › 💃 Step 5</sub>

# 💃 Step 5 · Movements and expressions

<sub>Dec 26, 2026 · [← Step 4](04-public-repo-and-samples.md) · Next: typed chat</sub>

| 🧑 I decided and checked | 🤖 Claude did |
| --- | --- |
| What counts as done. Asked for clean groundwork with interfaces, so that others can build on it later. After seeing the first version, raised two points: she was still too big, and her movements were choppy and unnatural. Chose three quarters of the size. Accepted it on my own desktop | Looked at what the three models contain, wrote the code for bones, movements, expressions and the menu, checked every movement with series of screenshots, measured the frame rate to find the cause of the choppiness, and redid the movements |

## 🎯 Goal

Up to the last step she stood on the desktop like a statue: no blinking, no breathing, always the same face.

**Done when**: she blinks, breathes and stretches, and her expression can be changed. For the sample characters and for my own character.

I added one more wish: this project is open source, so the groundwork should be clean and have **interfaces**, so that other people can later add their own movements and features right on top.

## 🔨 What was done

1. **First, look at what the models contain.** The three models differ a lot:

   | | Sample characters A and C | My own character |
   | --- | --- | --- |
   | Bones | A full human skeleton, fingers included | A full human skeleton, fingers included |
   | Animations in the file | None | None |
   | Expressions | 14 groups of face shapes stored in the model | None. The face is a "sticker sheet", and a new expression means another picture |
   | Hair that swings | Settings come with the model | No settings |

2. **Decision: movements are code, not movement files.** None of the three models brings animations. Many free movement files on the web may not be passed on, and this repository is public. Movements worked out by code do not have that problem, and they work for any human-shaped model.
3. **One way to turn bones**: first came a layer called `CharacterBones`, so that "head 10 degrees forward" is the same sentence for all three models. See [Movements](../features/movements.md).
4. **Blinking, breathing, stretching**: added one at a time, each checked with a series of screenshots.
5. **One way to change the face**: the rest of the app only says a name such as `happy`. Two completely different kinds of faces each carry it out. See [Expressions](../features/expressions.md).
6. **Headroom for the window**: the window used to be only a little taller than she is, so hands above the head would have been cut off. Now there is 20% more window above her. Her size, place and look must not change because of that, so the screenshots were compared once more afterwards.
7. **Right-click menu**: stretch, change expression, quit. See [Right-click menu](../features/right-click-menu.md).
8. **The first version went onto my desktop.** After looking at it I raised two points: she is still a bit big, and the movements are stiff and look choppy, not continuous.
9. **Second version**: three quarters of the size, the cause of the choppiness found and fixed, and the movements redone to look more natural.

<img src="../assets/stretch.png" alt="Nine moments of sample character A stretching" width="100%">

<sub>Sample character A stretching once, in the second version. The background is a plain test picture, not my desktop.</sub>

## 🧱 Problems, and 🔧 how they were solved

| | Problem | Solution |
| :-: | --- | --- |
| 1 | **Hands crossed above the head in the stretch**: the arms turned inwards while still going up, too early | They now go up first and only come together past the halfway point. This was seen in the series of screenshots |
| 2 | **Her breathing could not be seen**: measured, her outline changed by only 2 to 7 pixels in the picture that is drawn three times larger | Made it large enough to see |
| 3 | **Raised hands would leave the window**: the window was sized for her standing height | The window grows by 20% upwards only, and the camera's view grows upwards only, so her size and place stay the same. Compared with before the change, 945 of the 283,914 pixels on sample character A differ, all of them thin lines along her outline. She moves now, so a match down to the last pixel is not possible |
| 4 | **The menu would freeze her**: the Windows function that shows a menu waits until the menu closes. Written the most direct way, nobody would draw her while the menu is open | So another thread shows the menu, from the start. See [Right-click menu](../features/right-click-menu.md) |
| 5 | **The menu lost its connection to the app**: during trials in a copy of the project, every fresh build gave new scripts a new id, and the scene's link to the menu script broke | The id files (`.meta`) from the first build were stored in the real project. The ids no longer change |
| 6 | **It looked choppy** (my point) | See below |
| 7 | **The movements were stiff** (my point): in the stretch every part started and stopped at the same moment, she hardly moved while standing, and my own character's hair and skirt were rigid | Every part of the stretch now has its own timing. She got small restless movements while standing. `LooseBones` was written for models without their own settings, so that hair and skirts swing |
| 8 | **She was too big** (my point) | The window height went from 38% of the screen to 28.5%, which is three quarters of before |
| 9 | **Not fully verified**: while testing the menu, an Esc key press sent by a program did not close it. After one change this was not tested again, because I was using the computer at that time and a simulated key press could have landed in the window I was working in | A mouse click outside the menu closes it, and that was tested. Keyboard use is listed under "Limits" on that page |

### Problem 6 in detail

"Choppy" can have several causes, and each needs a completely different fix. So: measure first, then change.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    q["It looks choppy"] --> a{"Is the time between<br>two pictures even?"}
    a -- "uneven" --> b["Something slows the app<br>down now and then:<br>find out which step"]
    a -- "even" --> c{"How many pictures<br>per second?"}
    c -- "only 30" --> d["The limit is too low"]
    c -- "60 or more" --> e["The movement itself<br>is the problem"]
```

Claude temporarily added a small piece of code that exists only for measuring. It notes how long passes between every two pictures. Measured on my desktop with the same app plus that code, 6 seconds per setting:

| Setting | Pictures per second | Time between two, without the most extreme 1% |
| --- | :-: | :-: |
| The app as it was: limit 30 | 30.0 | 32.8 to 33.8 ms |
| Limit changed to 60 | 60.0 | 16.1 to 17.1 ms |
| Limit changed to 120 | 120.0 | 8.1 to 8.5 ms |
| Following the screen, one picture per refresh | 119.8 | 5.8 to 11.1 ms |
| Following the screen, one picture per two refreshes | 54.9 | 2.0 to 35.0 ms |

What this shows:

- The app is not struggling at all. With the limit at 120 it draws a steady 120. So drawing, reading back the silhouette and checking that the window is on top were not the cause.
- The cause was the limit of 30. It was added in step 3 to save power: 30 pictures per second while the mouse is not on her. As long as she did not move, nobody could tell. Once she moved, it showed.
- The two "following the screen" settings were uneven, so they were not used. The choice was a fixed limit of 60: even, and the share of the processor only went from about 0.9% to 1.4%.

So both paths of the diagram were taken: first the limit went to 60, then the movement itself was reworked (problem 7).

One more thing happened on the way: part of what I saw when I said "choppy" were test programs. They saved a screenshot to disk in every frame and were very slow because of that. The real app was not that slow, but 30 really was too few.

## 💡 What I learned

- 📏 Measure first, then change. "Choppy" had several possible causes, and the numbers pointed at one right away.
- 🎞️ Smoothness has two parts: how many pictures per second, and how the movement itself is designed. Fixing only one is not enough.
- 🎭 The trick that makes a movement look alive is **staggering**: no two parts start at the same moment, and no two stop at the same moment.
- 🔌 An interface makes two completely different things look the same from outside. A third kind can be added later without touching anything else.
- 🖥️ Size and feel have to be judged on the real desktop. A size that looked right in test screenshots was still too big there.
- 🔁 A change that "should not alter the look", such as a taller window, still gets compared with the earlier screenshots.

## 📂 Where to look

- [`unity/Assets/Tsukumo/Characters/`](../../unity/Assets/Tsukumo/Characters): `Character.cs`, `CharacterBones.cs`, `Movement.cs`, `LooseBones.cs`, `IFace.cs`, `VrmFace.cs`
- [`unity/Assets/Tsukumo/Desktop/`](../../unity/Assets/Tsukumo/Desktop): `CharacterMenu.cs`, `NativeMenu.cs`, and `headroom` and `frameRate` in `DesktopCompanion.cs`
- Features: [Movements](../features/movements.md), [Expressions](../features/expressions.md), [Right-click menu](../features/right-click-menu.md)
- Commits: `Add movements, expressions and a right-click menu`, `Describe movements, expressions and the menu`
