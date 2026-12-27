<p align="right"><a href="README.zh.md"><img src="../docs/assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../README.md) › 💻 Program</sub>

# 💻 Program

A Unity project for Windows. Unity is a free tool for making 3D apps and games.

| | Folder | What is inside |
| :-: | --- | --- |
| 🪟 | [`Assets/Tsukumo/`](Assets/Tsukumo) | My code: the desktop window and the build menu. [What each file does](../docs/how-it-works.md#-where-the-code-is) |
| 🎬 | `Assets/Scenes/` | An almost empty starting scene: camera and light |
| ⚙️ | `Assets/Settings/`, `ProjectSettings/`, `Packages/` | Settings and package lists managed by Unity |

## ▶️ Try it

The scene has no character yet, so for now you add a model by hand.

1. Install Unity **2021.3.45f2** with Unity Hub, then open this `unity` folder.
2. Open `Assets/Scenes/Main.unity` and drag in a 3D model (`.glb` or `.fbx`) of your own.
3. Point the camera at the model and add the **Desktop Companion** component to the camera.
4. Choose **Tsukumo → Build desktop app from open scene**, then start the app from the folder that opens.

The see-through window works only in the built app, not inside the Unity editor. To close the app, end `Tsukumo` in Task Manager.
