<p align="right"><a href="right-click-menu.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [⚙️ Features](README.md) › 📋 Right-click menu</sub>

# 📋 Right-click menu

## 👀 What it does

Click the right mouse button on her body and a menu opens. It is **one list** of everything she can do right now:

- **Movements** come first, eleven at the moment. She does the one you click right away, once.
- **Expressions** follow below a line: every expression this character has. The current one has a tick. A click changes her face and her body together, and she stays that way until you pick another one.
- **Quit** is at the bottom and closes the app. Before this existed, the only way was the Task Manager.

<img src="../assets/menu.en.svg" alt="Drawing: the little spirit stands on the taskbar, the mouse right-clicks on her, and one list opens beside her: Wave, Nod, Bow and more, then below a line Neutral with a tick, Happy, Angry and more, then below another line Quit. Notes beside the list say that a movement is done once and that an expression stays" width="100%">

<sub>A drawing, not a screenshot, and it shows only the first three of each kind. The menu itself is an ordinary Windows menu and looks like the other menus on your system.</sub>

On a Chinese Windows the menu is in Chinese, on any other Windows it is in English. A click anywhere outside the menu closes it.

A right-click beside her body opens no menu. That click reaches the app behind her, just like a [left click](mouse-and-dragging.md).

## 🧠 How it works

### Why Windows' own menu

Her window is only a little larger than she is. A menu drawn inside that window would not fit, and whatever stuck out would be cut off.

A Windows menu is a small window of its own and can appear anywhere on the screen. Near a screen edge it opens the other way by itself, and on screens with different scaling it adjusts its size. We do not have to care about any of that.

### Where the entries come from

The menu is not fixed. Every time it opens, [`CharacterMenu`](../../unity/Assets/Tsukumo/Desktop/CharacterMenu.cs) asks the character two questions: which [movements](movements.md) do you know? Which [expressions](expressions.md) do you have? Then it puts both answers into the one list.

So when she learns a new movement later, or when you use a model with more expressions, the menu follows by itself and this file stays untouched.

### Why one list

At first the menu had two entries, "Movement" and "Expression", and each opened a list of its own. That split looked tidy in the code, but not on the desktop: an expression also moves her body, and a movement can change her face, so from outside the two are almost the same kind of thing. Having to decide first which of the two lists something is in was one step too many. Now everything is in one list, and nothing has to be opened first.

One difference is left, and the line in the list stands for it: a movement ends by itself, an expression stays until the next one.

### Why she does not freeze

The Windows function that shows a menu has one peculiarity: it waits. It only hands control back when you have chosen an entry or closed the menu.

One "worker" inside a program that does things in order is called a **thread**. The thread that draws her is the main thread. If the main thread showed the menu, it would stand there waiting. Nobody would draw her while the menu is open, and she would look frozen.

So another thread shows the menu:

```mermaid
%%{init: {"sequence": {"mirrorActors": false}}}%%
sequenceDiagram
    actor You
    participant Main as Main thread
    participant Menu as Menu thread
    participant Win as Windows
    You->>Main: right-click on her
    Main->>Main: what can she do?
    Main->>Menu: show this menu
    Menu->>Win: open it, then wait
    Note over Main: she keeps breathing
    You->>Win: click "Wave"
    Win-->>Menu: which entry
    Menu-->>Main: leaves a note
    Main->>Main: next frame: do it
```

The last two steps are deliberate: Unity allows only the main thread to touch the character. So the menu thread does nothing itself. It only leaves a note saying which entry was chosen. The main thread looks for a note in every frame and does what it says.

### How it knows the right-click was on her

It uses the same [silhouette](mouse-and-dragging.md) as the left button. In every frame, [`DesktopCompanion`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) asks Windows whether the right button is down. At the moment it goes down, if the mouse is on her body and her window is the one in front at that spot, it sends out a notice called `MenuRequested`. `CharacterMenu` hears it and opens the menu.

If the two mouse buttons are swapped in Windows' settings, they are swapped here too.

## 🔌 Adding a menu entry

New movements and expressions need no change to the menu. For anything else, add one line to `Open` in `CharacterMenu.cs`, with the text to show and what to do when it is chosen:

```csharp
menu.Add(Label("Hello"), () => Debug.Log("hello"));
```

To show it in Chinese on a Chinese Windows, add a line such as `["Hello"] = "打个招呼"` to the `Chinese` table at the top of the same file.

A list that opens from an entry is still possible, for example when the menu grows later: make a second `NativeMenu`, fill it in the same way, and add it with `menu.Add(Label("More"), other)`.

## ⚠️ Limits

- After using the menu, the window you were typing in may no longer be the active one. Click it once first. The reason: a menu needs a window that owns it, so the app makes a small invisible one, and that one becomes the active window while the menu is open.
- The menu was only tested with the mouse, not with the keyboard.
- Menu texts exist in Chinese and English only. Expressions beyond the seven agreed names are shown with the name stored in the model. The same goes for movements you add: they are shown with the name they were added under.
- Only one menu can be open at a time.
- With many movements and expressions the list gets long. At the moment it has about twenty entries.

## 📂 Where the code is

| File | Part | What it does |
| --- | --- | --- |
| [`DesktopCompanion.cs`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | `Update`, `MenuRequested` | Notices a right-click on her body and sends the notice |
| [`NativeWindow.cs`](../../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) | `SecondaryButtonDown` | Asks Windows whether the right button is down |
| [`CharacterMenu.cs`](../../unity/Assets/Tsukumo/Desktop/CharacterMenu.cs) | `Open` | Decides what is in the menu |
| | `Label` | Picks Chinese or English |
| [`NativeMenu.cs`](../../unity/Assets/Tsukumo/Desktop/NativeMenu.cs) | `Open`, `Run` | Show the Windows menu on another thread |
| | `RunChosen` | Back on the main thread, does what was chosen |
