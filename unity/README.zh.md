<p align="right"><a href="README.md"><img src="../docs/assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../README.zh.md) › 💻 程序</sub>

# 💻 程序

这是一个 Windows 上的 Unity 项目。Unity 是用来做 3D 程序和游戏的免费工具。

| | 文件夹 | 内容 |
| :-: | --- | --- |
| 🪟 | [`Assets/Tsukumo/`](Assets/Tsukumo) | 自己的代码：桌面窗口和打包菜单。[每个文件的作用](../docs/how-it-works.zh.md#-代码在哪) |
| 🎬 | `Assets/Scenes/` | 几乎空白的起始场景，只有相机和灯光 |
| ⚙️ | `Assets/Settings/`、`ProjectSettings/`、`Packages/` | 由 Unity 管理的设置和插件清单 |

## ▶️ 试一试

场景里还没有角色，所以现在要手动放一个模型。

1. 用 Unity Hub 安装 Unity **2021.3.45f2**，打开这个 `unity` 文件夹。
2. 打开 `Assets/Scenes/Main.unity`，把你自己的 3D 模型（`.glb` 或 `.fbx`）拖进去。
3. 让相机对准模型，给相机加上 **Desktop Companion** 组件。
4. 点菜单 **Tsukumo → Build desktop app from open scene**，在弹出的文件夹里启动程序。

透明窗口只在打包后的程序里有效，在 Unity 编辑器里看不到。要关闭程序，请在任务管理器里结束 `Tsukumo`。
