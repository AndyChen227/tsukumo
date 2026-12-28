<p align="right"><a href="glossary.zh.md"><img src="assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../README.md) › [📘 Docs](README.md) › 📖 6 · Glossary</sub>

# 📖 6 · Glossary

Every special word used in these pages, in plain language. The words are grouped by topic, not by alphabet, because words of one topic explain each other.

[🪟 Windows](#-windows-and-the-desktop) · [🎨 Pictures](#-pictures-and-colour) · [🧍 3D characters](#-3d-characters) · [💃 Movements](#-movements-and-expressions) · [🧰 Unity](#-unity) · [🌳 Git and GitHub](#-git-and-github) · [🧪 How the project is run](#-how-the-project-is-run)

Words for the planned parts have a group of their own: [🌱 The platform and AI](#-the-platform-and-ai)

## 🪟 Windows and the desktop

| Word | Meaning | More |
| --- | --- | --- |
| **Window** | A rectangle on the screen that belongs to one program | [Transparent window](features/transparent-window.md) |
| **Frame** | The border and title bar that Windows draws around a window. Not the same as a frame of animation, see below | |
| **Taskbar** | The bar, usually at the bottom of the screen, with the Start button and the running programs | |
| **Work area** | The screen without the taskbar | [Where she stands](features/position-and-screens.md) |
| **Topmost** | A mark on a window that keeps it above all ordinary windows. Also called "always on top" | [Where she stands](features/position-and-screens.md) |
| **Focus**, **active window** | The one window that receives what you type | [Where she stands](features/position-and-screens.md) |
| **Click-through** | A window that lets mouse clicks pass to whatever is behind it | [Mouse and dragging](features/mouse-and-dragging.md) |
| **DWM** | Desktop Window Manager. The part of Windows that stacks the pictures of all windows into the image on the screen | [Transparent window](features/transparent-window.md) |
| **Scaling** | A Windows setting that makes everything larger on screens with very fine pixels, for example 200% | [Where she stands](features/position-and-screens.md) |
| **Windows functions** | Services that Windows offers to every program, such as "move this window". Programmers call them the Win32 API | [`NativeWindow.cs`](../unity/Assets/Tsukumo/Desktop/NativeWindow.cs) |
| **`.exe` file** | A program that Windows can start. Explorer often hides the `.exe` ending | [Building the app](features/building-the-app.md) |
| **Start argument** | Extra text after a program's name when it is started, such as `-character sample-c` | [Loading a character](features/character-loading.md) |

## 🎨 Pictures and colour

| Word | Meaning | More |
| --- | --- | --- |
| **Pixel** | One dot of a picture | |
| **Alpha** | The fourth number of a pixel, next to red, green and blue. It says how solid the pixel is: 0 is see-through, 1 is solid | [Transparent window](features/transparent-window.md) |
| **Premultiplied alpha** | Colour that has already been multiplied by its alpha. Windows expects this | [Smooth edges](features/smooth-edges.md) |
| **Gamma** | The curve between the numbers stored for a colour and the amount of light on the screen | [Smooth edges](features/smooth-edges.md) |
| **Aliasing** | Stair steps along slanted or curved edges | [Smooth edges](features/smooth-edges.md) |
| **Oversampling** | Drawing a picture larger than needed and averaging it down, to smooth the edges | [Smooth edges](features/smooth-edges.md) |
| **Frame** (of animation) | One picture of a moving image. The app draws 60 per second | [Movements](features/movements.md) |
| **Graphics card** | The part of a PC that draws pictures. Also called GPU | |
| **Shader** | A small program that runs on the graphics card, once for every pixel | [Smooth edges](features/smooth-edges.md) |
| **Swapchain** | The small set of pictures a program takes turns drawing into and showing | [Transparent window](features/transparent-window.md) |
| **Post-processing** | Effects applied to the whole picture after everything has been drawn | [Transparent window](features/transparent-window.md) |
| **Mask**, **silhouette** | A small black and white picture of the character's shape | [Mouse and dragging](features/mouse-and-dragging.md) |

## 🧍 3D characters

| Word | Meaning | More |
| --- | --- | --- |
| **Model** | The 3D shape of a character, together with its colours | |
| **Bone**, **skeleton** | Invisible sticks inside a model. Turning a bone moves the body around it | [Movements](features/movements.md) |
| **T-pose** | The pose in which models are saved: standing, arms straight out to the sides | [Loading a character](features/character-loading.md) |
| **VRM** | A file format for 3D characters with a standard skeleton | [Character folders](character-format.md) |
| **`.glb`**, **glTF** | A common file format for 3D models of any kind. VRM is built on top of it | [Journal step 2](journal/02-character-in-unity.md) |
| **Renderer** | The part that decides how surfaces are drawn | [Journal step 2](journal/02-character-in-unity.md) |
| **Toon shading** | Drawing a 3D model like a cartoon: flat colours, hard shadow edges, an outline | [Journal step 2](journal/02-character-in-unity.md) |
| **Camera** | The viewpoint from which Unity draws the scene | [Loading a character](features/character-loading.md) |
| **View angle** | How wide the camera sees. Also called field of view | [Loading a character](features/character-loading.md) |
| **Outfit** | One set of clothes. In this project, one outfit is one model file | [Character folders](character-format.md) |

## 💃 Movements and expressions

| Word | Meaning | More |
| --- | --- | --- |
| **Movement** | In this project: something she plays from beginning to end and that code works out, with her body and her face together, such as a wave, the stretch or being happy for a moment | [Movements](features/movements.md) |
| **Posture** | In this project: the way she stands between two movements. At the moment that is fists on her hips | [Movements](features/movements.md) |
| **Forward kinematics** (FK) | Posing a body by saying how far each bone turns | [Movements](features/movements.md) |
| **Inverse kinematics** (IK) | Posing a limb by saying where its end has to be. The app works out how the joint in between bends | [Movements](features/movements.md) |
| **Frame rate** | How many frames are drawn per second. The higher, the more continuous a movement looks | [Movements](features/movements.md) |
| **Easing** | Starting slowly and stopping slowly, instead of moving at one steady speed | [Movements](features/movements.md) |
| **Perlin noise** | A number that drifts smoothly and never repeats. Used to imitate the small swaying of someone standing | [Movements](features/movements.md) |
| **Expression** | A face with a name, such as `happy`. Every movement says which one is on her face at each moment, and how much of it | [Expressions](features/expressions.md) |
| **Blend shape** | A "reshaped face" stored in a model. It can be mixed with the ordinary face in any proportion | [Expressions](features/expressions.md) |
| **Texture** | A picture that is laid onto the surface of a model | [Expressions](features/expressions.md) |
| **Texture coordinates**, **UV** | Which spot of the texture belongs to each point of the model's surface | [Expressions](features/expressions.md) |
| **Interface** | An agreement: whatever happens inside, it is used in the same way from outside | [Expressions](features/expressions.md) |
| **Thread** | One "worker" inside a program that does things in order. A program can have several | [Right-click menu](features/right-click-menu.md) |

## 🧰 Unity

| Word | Meaning | More |
| --- | --- | --- |
| **Unity** | A free tool for making 3D apps and games | [Journal step 1](journal/01-project-setup.md) |
| **Unity Hub** | The small program that installs Unity versions and opens projects | |
| **Project** | The folder of source files that Unity works with. Here it is [`unity/`](../unity/README.md) | |
| **Editor** | The Unity window in which a project is edited and tried out | |
| **Scene** | One "room" in a project, with the things that are in it: a camera, a light, a character | |
| **Component** | A part that is attached to a thing in a scene and gives it an ability. `DesktopCompanion` is one | [How the parts fit together](architecture.md) |
| **Package** | An add-on that gives Unity a new ability, listed in `Packages/manifest.json` | [Journal step 2](journal/02-character-in-unity.md) |
| **URP** | Universal Render Pipeline. One of Unity's drawing systems, and the one this project uses | |
| **C#** | The programming language of the project's code. Pronounced "C sharp" | |
| **Build** | Turning the project into an app that runs without Unity | [Building the app](features/building-the-app.md) |
| **Asynchronous** | Something that runs while the program carries on, instead of making it wait | [Loading a character](features/character-loading.md) |
| **Log file** | A text file in which a program writes down what it did and what went wrong | |
| **JSON** | A common text format for names and values, such as `"name": "Mochi"` | [Character folders](character-format.md) |

## 🌳 Git and GitHub

| Word | Meaning | More |
| --- | --- | --- |
| **Git** | A tool that saves every version of a project | [Journal step 1](journal/01-project-setup.md) |
| **GitHub** | A website that keeps a copy of a git project online | |
| **Repository** | A project as git stores it: all files and their whole history | |
| **Commit** | One saved version, with a short note about what changed | |
| **History** | All commits, from the first to the newest. Deleted files can still be found there | [Journal step 4](journal/04-public-repo-and-samples.md) |
| **Push** | Sending new commits from the PC to GitHub | |
| **Clone** | Downloading a whole repository | |
| **`.gitignore`** | A list of files that git must not save | [Journal step 1](journal/01-project-setup.md) |
| **README** | The page that GitHub shows first for a folder | |
| **License** | The rules for what others may do with a work | [`LICENSE`](../LICENSE) |
| **MIT License** | A short license for code: use it for anything, keep the notice | |
| **CC0** | A statement by which authors give up all rights to a work. The sample characters are **not** CC0 | [`NOTICE.md`](../characters/NOTICE.md) |
| **Open source** | A program whose source files are public and may be reused under a license | |

## 🌱 The platform and AI

These words come from [the platform idea](platform/README.md) and describe parts that are not built yet.

| Word | Meaning | More |
| --- | --- | --- |
| **Platform** | Something that does only the basics and lets others add to it. A phone's system is a platform | [The platform idea](platform/README.md) |
| **Core** | The part of the program that stays the same and connects characters with skills | [How the core works](platform/core.md) |
| **Request slip** | What a feature hands to the core when it wants her to say or do something. It says who it is from, what to say, which movement, and how urgent it is | [How the core works](platform/core.md) |
| **Skill** | A few plain sentences that tell her how to do one new thing | [Adding a skill](platform/skills.md) |
| **Building block** | One of the core's five basic abilities: timer, notebook, speaking, asking, messages | [Adding a skill](platform/skills.md) |
| **AI model** | A program that understands and writes human language. It usually runs on an AI company's computers | [AI models and keys](platform/ai-models.md) |
| **API** | The door for programs. Through it, one program uses the service of another | [AI models and keys](platform/ai-models.md) |
| **Key** (API key) | What opens that door: a long row of letters and digits, to be guarded like a password | [AI models and keys](platform/ai-models.md) |
| **Retargeting** | Using one movement for characters with different bodies | [Checklist for a new character](platform/new-character.md) |
| **Redistribution** | Passing someone else's file on to other people | [Checklist for a new character](platform/new-character.md) |
| **Local mailbox** | The place on your PC where she receives messages from other programs and hardware | [Connecting hardware](platform/hardware.md) |
| **STM32** | A family of very small computer chips that can read sensors | [Connecting hardware](platform/hardware.md) |
| **Firmware** | The program inside a chip | [Connecting hardware](platform/hardware.md) |
| **Workshop** | A place to share your work and download that of others | [Workshops](platform/workshop.md) |

## 🧪 How the project is run

| Word | Meaning | More |
| --- | --- | --- |
| **Stage** | A large part of the plan with one goal, such as "a companion on the desktop" | [Project plan](plan.md) |
| **Step** | One piece of work inside a stage, small enough to test by itself | [Journal](journal/README.md) |
| **Accept** | I try a finished step on my own PC and say yes. Only then the next step begins | [Project plan](plan.md#-how-one-step-is-run) |
| **Step card** | Three lines written down before a step starts: the goal, when it is finished, and what is not part of it | [Project plan](plan.md#-step-cards) |
| **Framework** | What is settled first and followed from then on: the stages and their order, the step cards, the rules of the core, the three layers | [Before you start](../CLAUDE.md) |
| **`CLAUDE.md`** | The rules written for Claude. Claude Code reads this file by itself when it works in this repository | [Before you start](../CLAUDE.md) |
| **Regression test** | Checking again that old things still work after something new was added | [Journal step 4](journal/04-public-repo-and-samples.md) |
| **Sample character** | One of the two characters that come with the repository, so that anyone can try the app | [`characters/`](../characters/README.md) |
| **Tsukumogami** | In Japanese folklore, an old object that wakes up with a spirit of its own. The project's name comes from it | |
