<p align="right"><a href="README.md"><img src="../docs/assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../README.zh.md) › 💻 程序</sub>

# 💻 程序

这是一个 Windows 上的 Unity 项目。Unity 是用来做 3D 程序和游戏的免费工具。

| | 文件夹 | 内容 |
| :-: | --- | --- |
| 🪟 | [`Assets/Tsukumo/`](Assets/Tsukumo) | 项目自己的代码：桌面窗口、读取角色和打包菜单。[每个文件的作用](../docs/how-it-works.zh.md#-代码在哪) |
| 🎬 | `Assets/Scenes/` | 起始场景：一台会读取角色的相机，和一盏灯 |
| ⚙️ | `Assets/Settings/`、`ProjectSettings/`、`Packages/` | 由 Unity 管理的设置和插件清单 |

## 🚀 试一试

需要 Windows、[Git](https://git-scm.com/)，以及用 Unity Hub 安装的 Unity **2021.3.45f2**。

1. 在 Unity Hub 里打开这个 `unity` 文件夹。第一次会比较慢，因为 Unity 要下载插件。
2. 打开 `Assets/Scenes/Main.unity`，按 ▶ 就能在 Unity 里看到示例角色 A。
3. 点菜单 **Tsukumo → Build desktop app from open scene**，在弹出的文件夹里启动 `Tsukumo.exe`。

想用另一个角色启动，就在那个文件夹里运行：

```powershell
.\Tsukumo.exe -character sample-c
```

`sample-c` 是程序旁边 `characters` 里的文件夹名。透明窗口只在打包后的程序里有效，在 Unity 里看不到。要关闭程序，请在任务管理器里结束 `Tsukumo`。

## 🧩 用到的别人的作品

读取角色文件用的是 [UniVRM](https://github.com/vrm-c/UniVRM)（MIT 许可证）。Unity 会下载 0.127.2 版，因为从 0.128.0 起需要 Unity 2022.3。
