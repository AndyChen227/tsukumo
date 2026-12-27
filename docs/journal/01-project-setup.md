<p align="right"><a href="01-project-setup.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [📓 Journal](README.md) › 🧱 Step 1</sub>

# 🧱 Step 1 · Project set up

<sub>Dec 26, 2026 · Next: [Step 2 · A character in Unity →](02-character-in-unity.md)</sub>

| 🧑 I decided and checked | 🤖 Claude did |
| --- | --- |
| Use Unity. Keep my own character off GitHub for good. Do not upload the empty project yet | Checked which Unity was installed, created the project, wrote the ignore rules, verified them |

## 🎯 Goal

An empty Unity project, like the foundation of a house. Nothing to look at yet.

**Finished when:** the project opens without errors, and nothing private is among the files that would go to GitHub.

## 🔨 What was done

1. **Checked the PC.** Unity Hub 3.22.6 and Unity 2021.3.45f2 were already installed and the licence was active. A newer Unity was installed too, but this project uses 2021.3, because the cartoon renderer for my own character was written for that version.
2. **Wrote the ignore rules first.** Git is the tool that saves every version of the project, and GitHub is the website that keeps a copy online. Git remembers everything it has ever saved. A file that was saved once can still be found in the history after it is deleted. So the rules about what git must never save were written **before** the first save.
3. **Created the project** in the folder `unity/`, with three settings the renderer needs: URP 12 (Unity's drawing system), Forward rendering, and Direct3D 11 (the way Windows programs talk to the graphics card).
4. **Verified.** The files that would be uploaded were listed and read: 37 files, all of them settings of an empty project. The project was closed and opened again, without errors.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart LR
    subgraph pc["💻 The project folder on my PC"]
        direction TB
        a["unity/ · the program"]
        b["characters/ · samples"]
        c["unity/Assets/_Local/<br>my own character"]
        d["characters/<br>any other folder"]
    end
    gate{".gitignore<br>May git save this?"}
    a --> gate
    b --> gate
    c --> gate
    d --> gate
    gate -- "yes" --> hub["🌍 GitHub"]
    gate -- "no" --> stay["🔒 Stays on my PC"]
```

The rule is simple on purpose: everything private in the Unity project goes into **one** folder, and that whole folder is ignored. The public code never points at it, so the project opens without it.

## 🧱 Problems

1. **Ten quiet minutes.** The settings were applied by a small script that ran in the background. The script had a mistake, Unity stopped with an error, and nobody was looking at its log. The work only continued when I asked how it was going.
2. **I did not understand the first report.** It talked about "37 files" and a "Console", and I could not tell what I was supposed to do.
3. **"Why would we upload Unity?"** I thought the plan was to put the Unity program itself on GitHub.
4. **"Isn't a software project mostly code?"** I had expected code written in an editor like VS Code, with Unity only showing the character.

## 🔧 How they were solved

1. The script was corrected and run again, and this time its result was checked.
2. Claude explained it again with a picture I could follow: step 1 is only the foundation of the house, and an empty project is exactly what it should look like.
3. What gets uploaded is the **project made with Unity**, not Unity itself. Unity is like Word, and the project is like a document written in Word.
4. It **is** mostly code. The code is written in C# in ordinary text files that VS Code can open. Unity runs that code, draws the character, and packs everything into an app.

I also decided to wait with the upload. An empty project shows nothing, and saving it on my PC was enough for now.

## 💡 What I learned

- 🔒 Decide what is private **before** the first save. Git does not forget.
- 👀 Something that runs in the background needs someone to check how it ended. Waiting is not checking.
- 🗣️ If a report is too technical, ask for it again in plain words. The second explanation was the one I could use.
- 📦 A Unity project is a folder of source files. The app is made from them later.

## 📂 Where to look

- [`.gitignore`](../../.gitignore): the rules, with comments in two languages
- [`unity/ProjectSettings/`](../../unity/ProjectSettings): the settings Unity keeps for the project
- Commit: `Add Unity 2021.3 URP project and ignore rules`
