<p align="right"><a href="04-public-repo-and-samples.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [📓 Journal](README.md) › 🎭 Step 4</sub>

# 🎭 Step 4 · Public repository and sample characters

<sub>Dec 26, 2026 · [← Step 3](03-onto-the-desktop.md) · [Step 5 →](05-movements-and-expressions.md)</sub>

| 🧑 I decided and checked | 🤖 Claude did |
| --- | --- |
| Publish now, but tidy first. English and Chinese. Say openly that AI is used. Picked sample characters A and C and downloaded them. Said yes before every upload | Wrote the pages, compared the terms of free models, wrote the loader, found and fixed a conflict between two packages, tested with a fresh download |

## 🎯 Goal

Until this step the repository on GitHub was empty. People who may look at it should understand the project quickly, and anyone who downloads it should see a character on their own desktop. My own character stays private, so the public version needs characters of its own.

**Finished when:** a fresh download of the repository can be built into an app that shows a character, and nothing private is in the repository or its history.

## 🔨 What was done

1. **A plan for the repository.** Three folders at the top: `docs/`, `unity/`, `characters/`. Every page in English and Chinese, with a button to switch. The MIT License for code and text.
2. **Sample characters.** Claude compared models that are free to use. I chose the look I liked.

   | Option | Terms, as read on Dec 26, 2026 | Result |
   | --- | --- | --- |
   | VRoid's earlier samples, AvatarSample_1 to 4 | Released without any conditions (CC0) | Simplest terms, and Claude's recommendation. An older look |
   | **AvatarSample_A, B, C** by pixiv | pixiv's own terms: may be passed on for free, not CC0 | ✅ I chose A and C |
   | The sample model of the VRM format | Its own licence, the author must be credited. Not checked in detail | Not needed |
   | Characters from Mixamo | May be used in a work, but the files may not be handed out | ❌ Cannot be in a public repository |

   The two models are not under this repository's licence, so they travel with [their own notice](../../characters/NOTICE.md).
3. **First upload: 84 files.** At that moment the app could not show the samples yet. The home page said so, and its big picture was a drawing.
4. **Reading the samples.** The samples are `.vrm` files. The package UniVRM reads them. It was tried in a copy of the project first, and added to the real project only after both characters stood on the desktop.
5. **The loader.** A new component reads a character folder when the app starts. See [Loading a character](../features/character-loading.md).
6. **Second upload.** The drawing on the home page was replaced with real screenshots.
7. **A test like a stranger would do it.** The public files were downloaded into an empty folder, built and started. The new screenshots of A and C were compared with the earlier ones, and none of the compared pixels differed.

<img src="../assets/desktop.png" alt="Sample character A and sample character C, each standing in front of a plain test background with no window frame" width="80%">

<sub>Sample characters A and C in the app. The background is a plain test picture, not my desktop.</sub>

## 🧱 Problems, and 🔧 how they were solved

| | Problem | Solution |
| :-: | --- | --- |
| 1 | **The list of hidden things named the hidden thing.** The ignore rules contained my private character's name, and the ignore list itself is a public file | The names moved into an ignore file that never leaves my PC. The public list now ignores every character folder except the two samples. This was found before the first upload, so the history was cleaned before anyone could see it |
| 2 | **A stray paragraph in the licence file.** The licence was copied from another project of mine, together with a note that belongs to that project | Removed as soon as it was noticed. I then asked for it to be erased from the history too, so the history was rewritten and uploaded again. Someone who knows the full number of an old save can still open it until GitHub cleans up |
| 3 | **The newest UniVRM needs a newer Unity.** Versions from 0.128.0 on need Unity 2022.3 | Version 0.127.2 is used, and the exact version is written into the package list |
| 4 | **My own character became invisible.** After UniVRM was added, a new build of my private character showed nothing. The app already on my desktop, built earlier, was fine | See below |
| 5 | **A folder path with `..` in it** was rejected by one of Unity's functions during the first test build | The path is cleaned up before it is used |
| 6 | **Only one copy can run.** The app is set to run once at a time, and a test of character C quit at once, most likely because another copy was still open | Close the first one before starting the next |
| 7 | **Unexplained:** during the tests, the app on my own desktop closed once. It ended normally, not with a crash, and the cause was never found | Started again by hand |

### Problem 4 in detail

Two packages both said "I read `.glb` files": glTFast from step 2, and the new UniVRM. My own model is a `.glb` file.

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    glb["A .glb model file"] --> q{"Who reads it?"}
    q -- "before" --> a["glTFast"]
    q -- "after adding UniVRM" --> b["both want to"]
    a --> ok["✅ Character visible"]
    b --> bad["❌ Character invisible<br>in a new build"]
    b -. "fix: UniVRM is told<br>to leave .glb alone" .-> a
```

UniVRM has two official switches for exactly this. They are set in the project settings as `UNIGLTF_DISABLE_DEFAULT_GLB_IMPORTER` and `UNIGLTF_DISABLE_DEFAULT_GLTF_IMPORTER`.

The problem was only found because the old thing was tested again after the new thing was added:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    old["App built<br>before the change"] --> s1["Screenshot"]
    new["App built<br>after the change"] --> s2["Screenshot"]
    s1 --> cmp{"Compare<br>pixel by pixel"}
    s2 --> cmp
    cmp -- "differences" --> why["🔍 Find the cause, fix,<br>build again"]
    why --> new
    cmp -- "no differences" --> pass["✅ Nothing broke"]
```

After the fix, none of the 72,800 compared pixels differed. All of this happened in a separate copy. The app on my desktop was never replaced.

## 💡 What I learned

- 🕵️ A public file can give something away even when its purpose is to hide things. Read every public file once with a stranger's eyes.
- 🧽 History can be rewritten, but old copies linger. Checking before the first upload is far cheaper.
- 🔁 After adding something, test the things that were **not** changed. This is called a regression test.
- 📌 Write down the exact version of everything made by others. "The newest" changes without asking.
- ⚖️ One repository can hold things under different terms. The code is MIT, the sample models are not.
- 🙋 Saying "this does not work yet" on the home page was better than waiting until everything worked.

## 📂 Where to look

- [`characters/`](../../characters/README.md) and [`characters/NOTICE.md`](../../characters/NOTICE.md)
- [`unity/Assets/Tsukumo/Characters/CharacterLoader.cs`](../../unity/Assets/Tsukumo/Characters/CharacterLoader.cs)
- [`unity/Packages/manifest.json`](../../unity/Packages/manifest.json): the two lines that start with `com.vrmc`
- Commits: `Add licence, bilingual docs and program guide`, `Add bilingual home page and two sample characters`, `Load the sample characters when the app starts`, `Show real screenshots and explain character loading`
