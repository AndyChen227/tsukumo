<p align="right"><a href="02-character-in-unity.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [📓 Journal](README.md) › 🎨 Step 2</sub>

# 🎨 Step 2 · A character in Unity

<sub>Dec 26, 2026 · [← Step 1](01-project-setup.md) · Next: [Step 3 · Onto the desktop →](03-onto-the-desktop.md)</sub>

> 🔒 This step was done with my own character. She is private, so this chapter has no picture of her. The picture below shows sample character A instead.

| 🧑 I decided and checked | 🤖 Claude did |
| --- | --- |
| She must be shown full body, with my cartoon renderer. I watched the work in the open Unity window and accepted the look | Added the file reader, placed the model, installed and repaired the renderer, lowered the arms, set the light |

## 🎯 Goal

See the character inside Unity, from head to toe, drawn like an anime character instead of a plastic figure.

**Finished when:** she has an outline and cartoon shadows, and I think she looks good.

## 🔨 What was done

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    file["Model file<br>.glb"] --> reader["File reader<br>glTFast package"]
    reader --> plain["She stands in the scene<br>plain look, arms spread"]
    plain --> toon["Cartoon renderer<br>outline and flat shadows"]
    toon --> pose["Arms lowered"]
    pose --> light["Light adjusted"]
    light --> ok["✅ Accepted"]
```

1. **A reader for the model file.** My model is a `.glb` file, a common format for 3D models. Unity cannot open it by itself, so the package glTFast was added. A **package** is an add-on that gives Unity a new ability.
2. **Into the scene.** At first she looked plain: ordinary materials, arms spread wide, no outline.
3. **The cartoon renderer.** A **renderer** decides how surfaces are drawn. The usual one imitates real light with soft gradients. A cartoon renderer, also called toon shading, draws flat areas of colour with hard shadow edges and a dark outline, like a drawing.
4. **Arms lowered.** 3D characters are usually saved with their arms spread, because that makes them easier to build. For standing on a desktop the arms were turned down at the shoulders.
5. **The light.** It was set so that her face stays clean, while skirt, sleeves and hair throw shadows onto her body.

I had asked to watch, so the work was done in the Unity window that was open on my PC, and I could see each change appear.

<img src="../assets/compare-arms.png" alt="Left: sample character A with her arms straight out to the sides, cut off by the edges of the window. Right: the same character with her arms lowered" width="80%">

<sub>The same operation shown with sample character A. Left: how a model arrives. Right: arms lowered.</sub>

## 🧱 Problems

1. **Unity could not read the file.** A `.glb` file is nothing Unity knows by default.
2. **A message asked for a restart.** After the package was installed, a window said that a part called Burst had changed its version, and red lines appeared in the log. I sent a screenshot and asked what it meant.
3. **The renderer did not work at first.** Its author had never tried it inside the Unity editor, and one of its shader files had an error.
4. **A grey face.** The model's pictures already contain painted shadows. Under ordinary light the face got a second, real shadow on top and turned grey.
5. **Private parts in a public project.** A renderer is normally switched on in a settings file that the whole project shares. That file is public, and the renderer is private.

## 🔧 How they were solved

1. The package glTFast reads `.glb` files. It is public and listed in [`unity/Packages/manifest.json`](../../unity/Packages/manifest.json).
2. It was not an error in our work. The package had brought a newer version of another package, and Unity wanted to start fresh. After one restart the red lines were gone.
3. The one error was repaired without changing how the renderer looks.
4. The light and the renderer's settings were tuned until the face stayed clean.
5. The renderer is switched on by a small private component inside her own scene. The shared settings file was not touched, so the public project still opens without anything private.

## 💡 What I learned

- 🧩 Unity gets new abilities through packages. One line in a list is enough to add one.
- 🔁 "Please restart" is not the same as "something is broken".
- 🎭 How a character looks comes from three things: the model, the renderer and the light. Changing one changes the picture.
- 🚪 Keeping private things apart is more than hiding files. Public settings must not point at them either.

## 📂 Where to look

- [`unity/Packages/manifest.json`](../../unity/Packages/manifest.json): the line `com.unity.cloud.gltfast`
- Commit: `Add glTF import package and soften main light shadows`
- The private parts of this step are not in the repository.
