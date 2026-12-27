<!-- Home page: what Tsukumo is and where it stands -->

<p align="right"><a href="README.zh.md"><img src="docs/assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<div align="center">

# 👻 Tsukumo

**A little spirit living in your PC. She stands on your desktop, on top of your other windows.**<br>
One day she will chat, tease, remind you and cheer you on. I am building her one tested step at a time.

<img src="docs/assets/desktop.png" alt="Two screenshots of the app: sample character A and sample character C standing in front of a plain test background, with no window frame around them" width="85%">

[📘 Docs](docs/README.md) &nbsp;·&nbsp; [💻 Program](unity/README.md) &nbsp;·&nbsp; [🎭 Characters](characters/README.md) &nbsp;·&nbsp; [🗺️ Roadmap](docs/roadmap.md)

</div>

<sub>The name comes from *tsukumogami* (付喪神): in Japanese folklore, old objects that wake up with a spirit of their own. The pictures are real screenshots of the app in front of a plain test background. The two sample characters were made by pixiv's VRoid Project.</sub>

## 🚦 Where it stands

<img src="docs/assets/progress.en.svg" alt="Progress road with five stops, counted from the roadmap" width="100%">

| | Part | Today |
| :-: | --- | --- |
| ✅ | 🪟 Standing on the desktop | See-through window, always on top, draggable, clicks beside the body reach the app behind. Tested on two screens with different scaling |
| ✅ | 🎭 Sample characters | Two characters are included and load when the app starts. Switching while it runs is not built yet |
| ⏳ | 💃 Movements and expressions | Not built yet |
| ⏳ | 💬 Chat and speaking up by herself | Not built yet |
| ⏳ | ⏰ Reminders and homework list | Planned |

## 🪟 The interesting part so far

<img src="docs/assets/window.en.svg" alt="Four steps: an ordinary window, frame removed, background see-through, clicks beside the body reach the app behind" width="100%">

- 🖱️ **She only reacts where she is solid.** The program checks the picture under the mouse, so even a click between her legs goes to the app behind her.
- 🪜 **Smooth edges without losing transparency.** The usual smoothing erases the see-through information, so the picture is drawn three times larger and averaged down.
- 🖥️ **Two screens, one size.** Windows resizes her when she moves to a screen with other scaling; the program puts her back.

→ [How it works, step by step](docs/how-it-works.md)

## 🗂️ What is in this repository

| <a href="docs/README.md"><img src="docs/assets/folder-docs.svg" alt="docs" width="150"></a> | <a href="unity/README.md"><img src="docs/assets/folder-unity.svg" alt="unity" width="150"></a> | <a href="characters/README.md"><img src="docs/assets/folder-characters.svg" alt="characters" width="150"></a> |
| :-: | :-: | :-: |
| **[`docs/`](docs/README.md)** | **[`unity/`](unity/README.md)** | **[`characters/`](characters/README.md)** |
| How the window works, the character folder layout, the roadmap | The program itself, and how to open it | Two sample characters and their terms of use |

## 🤝 Built with AI, directed by me

I build this together with Claude, an AI assistant. Claude wrote the code so far, and the commits say so. What I do is decide, test and accept:

- 🎯 **What she is:** a proud but caring companion, text only at first, who stands on the desktop instead of living in a chat window.
- 🧪 **When a step is finished:** I try every step on my own PC, and the next one starts only after I accept it.
- 👗 **How characters work:** one folder per character, with outfits you name freely instead of fixed categories.

---

<sub>Code and documentation: [MIT License](LICENSE). The two sample character models are **not** covered by it. They belong to pixiv Inc. and are used under [pixiv's own terms](characters/NOTICE.md).</sub>
