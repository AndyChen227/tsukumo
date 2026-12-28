<p align="right"><a href="glossary.md"><img src="assets/lang-zh.svg" alt="中文 · Switch to English" height="34"></a></p>

<sub>[🏠 首页](../README.zh.md) › [📘 文档](README.zh.md) › 📖 6 · 名词表</sub>

# 📖 6 · 名词表

这些页面里用到的专门词汇，都在这里用大白话解释一遍。词是按主题分组的，没有按字母排，因为同一个主题的词可以互相解释。

[🪟 窗口和桌面](#-窗口和桌面) · [🎨 画面和颜色](#-画面和颜色) · [🧍 3D 角色](#-3d-角色) · [💃 动作和表情](#-动作和表情) · [🧰 Unity](#-unity) · [🌳 Git 和 GitHub](#-git-和-github) · [🧪 项目是怎么推进的](#-项目是怎么推进的)

计划中的部分用到的词，单独放在一组：[🌱 平台和 AI](#-平台和-ai)

## 🪟 窗口和桌面

| 词 | 意思 | 详细说明 |
| --- | --- | --- |
| **窗口** | 屏幕上属于某一个程序的一块长方形 | [透明窗口](features/transparent-window.zh.md) |
| **边框** | Windows 画在窗口外面的那一圈边和标题栏 | |
| **任务栏** | 通常在屏幕底部的那一条，上面有开始按钮和正在运行的程序 | |
| **工作区**（work area） | 屏幕去掉任务栏之后的部分 | [她站在哪里](features/position-and-screens.zh.md) |
| **置顶**（topmost） | 窗口上的一个标记，让它排在所有普通窗口之上 | [她站在哪里](features/position-and-screens.zh.md) |
| **焦点**、**激活的窗口** | 接收你打字内容的那一个窗口 | [她站在哪里](features/position-and-screens.zh.md) |
| **点击穿透**（click-through） | 窗口让鼠标点击穿过自己，落到后面的内容上 | [鼠标和拖动](features/mouse-and-dragging.zh.md) |
| **DWM** | 桌面窗口管理器（Desktop Window Manager）。Windows 里负责把所有窗口的画面叠成屏幕画面的部分 | [透明窗口](features/transparent-window.zh.md) |
| **缩放比例** | Windows 的一项设置，在像素很细的屏幕上把所有东西放大，比如 200% | [她站在哪里](features/position-and-screens.zh.md) |
| **Windows 函数** | Windows 提供给所有程序使用的服务，比如“移动这个窗口”。程序员叫它 Win32 API | [`NativeWindow.cs`](../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) |
| **`.exe` 文件** | Windows 可以直接启动的程序。文件管理器经常把 `.exe` 这个后缀藏起来 | [打包成程序](features/building-the-app.zh.md) |
| **启动参数** | 启动程序时写在程序名后面的附加文字，比如 `-character sample-c` | [读取角色](features/character-loading.zh.md) |

## 🎨 画面和颜色

| 词 | 意思 | 详细说明 |
| --- | --- | --- |
| **像素**（pixel） | 画面上的一个点 | |
| **alpha** | 像素除了红、绿、蓝之外的第四个数，表示这个像素有多“实”：0 是完全透明，1 是完全不透明 | [透明窗口](features/transparent-window.zh.md) |
| **预乘 alpha** | 已经事先乘过 alpha 的颜色。Windows 要求这样的颜色 | [平滑的边缘](features/smooth-edges.zh.md) |
| **gamma** | 颜色保存的数值和屏幕上实际光量之间的那条曲线 | [平滑的边缘](features/smooth-edges.zh.md) |
| **锯齿**（aliasing） | 斜线和曲线边缘上一格一格的台阶 | [平滑的边缘](features/smooth-edges.zh.md) |
| **超采样**（oversampling） | 把画面画得比需要的大，再缩小取平均，让边缘变平滑 | [平滑的边缘](features/smooth-edges.zh.md) |
| **帧**（frame） | 动态画面里的一张。程序每秒画 60 帧 | [动作](features/movements.zh.md) |
| **显卡** | 电脑里负责画图的部件，也叫 GPU | |
| **着色器**（shader） | 在显卡上运行的小程序，每个像素运行一次 | [平滑的边缘](features/smooth-edges.zh.md) |
| **交换链**（swapchain） | 程序轮流用来画和显示的一小组画面 | [透明窗口](features/transparent-window.zh.md) |
| **后期处理**（post-processing） | 全部画完之后，再对整张画面加的效果 | [透明窗口](features/transparent-window.zh.md) |
| **遮罩**、**剪影**（mask） | 一张记录角色形状的黑白小图 | [鼠标和拖动](features/mouse-and-dragging.zh.md) |

## 🧍 3D 角色

| 词 | 意思 | 详细说明 |
| --- | --- | --- |
| **模型** | 角色的 3D 形状，连同它的颜色 | |
| **骨骼**、**骨架** | 模型里面看不见的“小棍”。转动一根骨骼，它周围的身体就跟着动 | [动作](features/movements.zh.md) |
| **T-pose** | 模型保存时的姿势：站直，手臂向两侧平举 | [读取角色](features/character-loading.zh.md) |
| **VRM** | 一种 3D 角色的文件格式，带有标准的骨架 | [角色文件夹](character-format.zh.md) |
| **`.glb`**、**glTF** | 一种常见的 3D 模型文件格式，什么模型都能存。VRM 是在它的基础上做的 | [制作日志第 2 步](journal/02-character-in-unity.zh.md) |
| **渲染** | 决定物体表面怎么画出来 | [制作日志第 2 步](journal/02-character-in-unity.zh.md) |
| **卡通渲染**（toon shading） | 把 3D 模型画得像动画：颜色平涂，阴影边缘清楚，外面有描边 | [制作日志第 2 步](journal/02-character-in-unity.zh.md) |
| **相机** | Unity 画场景时所用的观察位置 | [读取角色](features/character-loading.zh.md) |
| **视角**（field of view） | 相机能看到多宽 | [读取角色](features/character-loading.zh.md) |
| **衣服**（outfit） | 一套服装。在这个项目里，一套衣服就是一个模型文件 | [角色文件夹](character-format.zh.md) |

## 💃 动作和表情

| 词 | 意思 | 详细说明 |
| --- | --- | --- |
| **动作**（movement） | 在这个项目里，指用代码算出来的、有头有尾的一段表演，身体和脸一起，比如招手、伸懒腰、开心一下 | [动作](features/movements.zh.md) |
| **站法**（posture） | 在这个项目里，指两个动作之间她怎么站。现在是双手叉腰 | [动作](features/movements.zh.md) |
| **正向运动学**（forward kinematics，FK） | 摆姿势的一种办法：说每根骨头转多少度 | [动作](features/movements.zh.md) |
| **反向运动学**（inverse kinematics，IK） | 摆姿势的另一种办法：说手或脚要在哪里，中间的关节怎么弯由程序去算 | [动作](features/movements.zh.md) |
| **帧率**（frame rate） | 每秒画多少帧。越高，动作看起来越连贯 | [动作](features/movements.zh.md) |
| **缓动**（easing） | 慢慢起步、慢慢停下，而不是匀速地动 | [动作](features/movements.zh.md) |
| **柏林噪声**（Perlin noise） | 一种平滑地漂来漂去、从不重复的数。用来模仿人站着时的小晃动 | [动作](features/movements.zh.md) |
| **表情**（expression） | 有名字的一种脸，比如 `happy`。每个动作自己说，哪一刻脸上是哪一种、有多少 | [表情](features/expressions.zh.md) |
| **形态键**（blend shape） | 模型里存着的一张“变了形的脸”，可以和平常的脸按比例混合 | [表情](features/expressions.zh.md) |
| **贴图**（texture） | 贴在模型表面上的图片 | [表情](features/expressions.zh.md) |
| **贴图坐标**（UV） | 模型表面的每个点对应贴图上的哪个位置 | [表情](features/expressions.zh.md) |
| **接口**（interface） | 一份约定：里面怎么做都行，但对外的用法是同一种 | [表情](features/expressions.zh.md) |
| **线程**（thread） | 程序里按顺序干活的一个“工人”。一个程序可以有好几个 | [右键菜单](features/right-click-menu.zh.md) |

## 🧰 Unity

| 词 | 意思 | 详细说明 |
| --- | --- | --- |
| **Unity** | 一个用来做 3D 程序和游戏的免费工具 | [制作日志第 1 步](journal/01-project-setup.zh.md) |
| **Unity Hub** | 用来安装各个版本的 Unity、打开项目的小程序 | |
| **项目**（project） | Unity 处理的那个源文件文件夹。在这里就是 [`unity/`](../unity/README.zh.md) | |
| **编辑器**（editor） | 用来编辑和试运行项目的 Unity 窗口 | |
| **场景**（scene） | 项目里的一个“房间”，以及房间里的东西：相机、灯、角色 | |
| **组件**（component） | 挂在场景里某个东西上的部件，给它一种能力。`DesktopCompanion` 就是一个组件 | [整体结构](architecture.zh.md) |
| **插件**（package） | 给 Unity 增加新能力的附加部件，列在 `Packages/manifest.json` 里 | [制作日志第 2 步](journal/02-character-in-unity.zh.md) |
| **URP** | 通用渲染管线（Universal Render Pipeline）。Unity 的几种画图系统之一，这个项目用的就是它 | |
| **C#** | 这个项目的代码所用的编程语言，读作“C sharp” | |
| **打包**（build） | 把项目变成不需要 Unity 就能运行的程序 | [打包成程序](features/building-the-app.zh.md) |
| **异步** | 一件事在后面进行，程序同时继续做别的，不用停下来等 | [读取角色](features/character-loading.zh.md) |
| **日志文件** | 程序用来记下自己做了什么、哪里出了错的文本文件 | |
| **JSON** | 一种常见的文本格式，用来写名称和数值，比如 `"name": "Mochi"` | [角色文件夹](character-format.zh.md) |

## 🌳 Git 和 GitHub

| 词 | 意思 | 详细说明 |
| --- | --- | --- |
| **git** | 保存项目每一个版本的工具 | [制作日志第 1 步](journal/01-project-setup.zh.md) |
| **GitHub** | 在网上保存 git 项目副本的网站 | |
| **仓库**（repository） | git 保存下来的整个项目：所有文件和它们的全部历史 | |
| **提交**（commit） | 保存下来的一个版本，附带一句说明改了什么 | |
| **提交记录**、**历史** | 从第一次到最新一次的所有提交。删掉的文件在这里仍然找得到 | [制作日志第 4 步](journal/04-public-repo-and-samples.zh.md) |
| **推送**（push） | 把新的提交从电脑传到 GitHub | |
| **克隆**（clone） | 把整个仓库下载下来 | |
| **`.gitignore`** | 一份名单，写着哪些文件 git 不能保存 | [制作日志第 1 步](journal/01-project-setup.zh.md) |
| **README** | GitHub 打开一个文件夹时最先显示的那一页 | |
| **许可证**（license） | 规定别人可以拿一件作品做什么的规则 | [`LICENSE`](../LICENSE) |
| **MIT 许可证** | 一种很短的代码许可证：怎么用都行，但要保留声明 | |
| **CC0** | 作者声明放弃对作品的全部权利。示例角色**不是** CC0 | [`NOTICE.md`](../characters/NOTICE.md) |
| **开源** | 程序的源文件是公开的，别人可以按许可证再次使用 | |

## 🌱 平台和 AI

这些词来自[平台构想](platform/README.zh.md)，说的是还没做的部分。

| 词 | 意思 | 详细说明 |
| --- | --- | --- |
| **平台** | 自己只做最基本的部分，让别人能在上面加东西。手机系统就是一个平台 | [平台构想](platform/README.zh.md) |
| **核心**（core） | 程序里一直不用换的那部分，把角色和功能接起来 | [核心怎么工作](platform/core.zh.md) |
| **请求单** | 功能想让她说话或做动作时交给核心的一张单子，上面写着谁交的、说什么、做什么动作、有多急 | [核心怎么工作](platform/core.zh.md) |
| **技能**（skill） | 一段写给她看的大白话，告诉她一个新功能该怎么做 | [加功能](platform/skills.zh.md) |
| **积木** | 核心提供的五种基本本事：定时、记事本、说话和表情、提问、收消息 | [加功能](platform/skills.zh.md) |
| **AI 模型** | 能看懂并写出人话的程序，通常运行在 AI 公司的电脑上 | [AI 模型和钥匙](platform/ai-models.zh.md) |
| **API** | 给程序走的门。一个程序通过它使用另一家的服务 | [AI 模型和钥匙](platform/ai-models.zh.md) |
| **key**（API key） | 开那扇门的钥匙，一长串字母和数字，要像密码一样保管 | [AI 模型和钥匙](platform/ai-models.zh.md) |
| **动作重定向**（retargeting） | 让同一个动作用在身材不同的角色身上 | [新角色清单](platform/new-character.zh.md) |
| **再分发**（redistribution） | 把别人的文件再发给其他人 | [新角色清单](platform/new-character.zh.md) |
| **本地信箱** | 她在你电脑里收消息的地方，别的程序和硬件都可以往里发 | [接硬件](platform/hardware.zh.md) |
| **STM32** | 一种很小的电脑芯片，可以读传感器 | [接硬件](platform/hardware.zh.md) |
| **固件**（firmware） | 装在芯片里的程序 | [接硬件](platform/hardware.zh.md) |
| **创意工坊**（workshop） | 分享和下载别人作品的地方 | [创意工坊](platform/workshop.zh.md) |

## 🧪 项目是怎么推进的

| 词 | 意思 | 详细说明 |
| --- | --- | --- |
| **阶段**（stage） | 计划里的一大块，有一个目标，比如“站上桌面的伙伴” | [项目规划](plan.zh.md) |
| **步骤**（step） | 阶段里的一小块工作，小到可以单独测试 | [制作日志](journal/README.zh.md) |
| **验收** | 一步做完后，我在自己的电脑上试，然后点头。这之后才开始下一步 | [项目规划](plan.zh.md#-每一步是怎么进行的) |
| **步骤卡** | 一步开工前写下的三行：目标、怎样算做完、这一步不做什么 | [项目规划](plan.zh.md#-步骤卡) |
| **框架** | 先定下来、后面都照着做的那些东西：阶段和顺序、步骤卡、核心的规矩、三层结构 | [开工须知](../CLAUDE.zh.md) |
| **开工须知**（`CLAUDE.md`） | 写给 Claude 的规矩。Claude Code 在这个仓库里干活时会自己读这个文件 | [开工须知](../CLAUDE.zh.md) |
| **回归测试** | 加了新东西之后，重新检查旧的东西是不是还正常 | [制作日志第 4 步](journal/04-public-repo-and-samples.zh.md) |
| **示例角色** | 仓库自带的两个角色，让任何人都能试用这个程序 | [`characters/`](../characters/README.zh.md) |
| **付喪神**（tsukumogami） | 日本民间传说里，用久了的物品会醒来，有自己的灵魂。项目的名字就来自这里 | |
