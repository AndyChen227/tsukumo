<p align="right"><a href="README.zh.md"><img src="../docs/assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../README.md) › 💻 Program</sub>

# 💻 Program

A Unity project for Windows. Unity is a free tool for making 3D apps and games.

| | Folder | What is inside |
| :-: | --- | --- |
| 🪟 | [`Assets/Tsukumo/`](Assets/Tsukumo) | The project's own code: the desktop window, loading characters and the build menu. [What each file does](../docs/how-it-works.md#-where-the-code-is) |
| 🎬 | `Assets/Scenes/` | The starting scene: a camera that loads a character, and a light |
| ⚙️ | `Assets/Settings/`, `ProjectSettings/`, `Packages/` | Settings and package lists managed by Unity |

## 🚀 Try it

You need Windows, [Git](https://git-scm.com/) and Unity **2021.3.45f2**, installed with Unity Hub.

1. Open this `unity` folder in Unity Hub. The first time takes a while, because Unity downloads the packages.
2. Open `Assets/Scenes/Main.unity`. Press ▶ to see sample character A inside Unity.
3. Choose **Tsukumo → Build desktop app from open scene**, then start `Tsukumo.exe` in the folder that opens.

To start with the other character, run this in that folder:

```powershell
.\Tsukumo.exe -character sample-c
```

`sample-c` is the name of a folder in `characters`, next to the app. The see-through window works only in the built app, not inside Unity. To close the app, end `Tsukumo` in Task Manager.

## 🧩 Made by others

Character files are read by [UniVRM](https://github.com/vrm-c/UniVRM) (MIT License). Unity downloads version 0.127.2, because later ones from 0.128.0 need Unity 2022.3.
