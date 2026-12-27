<p align="right"><a href="movements.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [⚙️ Features](README.md) › 💃 Movements</sub>

# 💃 Movements

## 👀 What it does

She is not a picture stuck onto the desktop. As long as the app runs, she keeps moving:

- **Breathing**: her chest rises and falls once every 4 seconds.
- **Blinking**: every 2 to 6 seconds, and now and then twice in a row.
- **Never quite still**: her weight drifts from one leg to the other, her head turns a little, her arms hang loosely.
- **Stretching**: by herself every 4 to 8 minutes, or right away from the [right-click menu](right-click-menu.md).
- **Hair and skirt** swing after the body.

<img src="../assets/stretch.png" alt="Nine moments of sample character A stretching: standing, hands rising in front, hands above the head on tiptoe, leaning to both sides, arms falling in a wide arc, standing again" width="100%">

<sub>Sample character A stretching once, saved from the running app every little while. The numbers are seconds since the start.</sub>

None of this is a recorded animation file. The app works it all out again for every frame. That is why it works for any human-shaped model, and why the repository needs no movement files made by others.

## 🧠 How it works

### Bones: what makes a model move

Inside a 3D character there is an invisible skeleton of **bones**: spine, neck, head, upper arm, lower arm, fingers and so on. Turn a bone, and the part of the body attached to it moves along. "Raise her hand" really means "turn the upper arm bone by some angle".

The trouble is that every model stores its bones in its own way. The same "raise the left arm by 30 degrees" can mean turning in completely different directions in two models.

[`CharacterBones`](../../unity/Assets/Tsukumo/Characters/CharacterBones.cs) makes this the same for all of them. Its rules:

- Every angle counts from the **T-pose**, with both arms straight out to the sides. Nearly every human-shaped model is made in this pose.
- Directions are the character's own: x is to her right, y is up, z is the way she faces.

So whoever writes a movement only says "head 10 degrees forward" and does not care which way this model's bones point. The same code works for sample characters A and C and for my own character.

### What happens in every frame

A **frame** is one picture of the animation. The app draws 60 of them per second. In every frame, [`Character`](../../unity/Assets/Tsukumo/Characters/Character.cs) works out the whole pose from the beginning:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["Back to standing<br>relaxed"] --> b{"In the middle of<br>a movement?"}
    b -- "yes" --> c["The movement sets<br>the pose for this moment"]
    b -- "no" --> d
    c --> d["Add breathing"]
    d --> e["Add the small<br>restless movements"]
    e --> f["Write the result to<br>the model's bones"]
    f --> g["Hair and skirt<br>swing after"]
    g --> h["Expression and<br>eyelids"]
```

Each layer **adds** a little turning on top of the one before. That is why she still breathes while she stretches, and why a blink does not interrupt anything else.

### Breathing

Breathing in is quicker than breathing out: one breath takes 4 seconds, 1.6 in and 2.4 out. While she breathes in, the chest leans back by 2.6 degrees, the shoulders rise a little, and the head turns slightly the other way. That last part matters: without it the face would bob up and down with the chest, and she would seem to nod.

### Blinking

<img src="../assets/blink.png" alt="Five close-ups of sample character A's eyes: open, nearly shut, shut, starting to open, open" width="90%">

<sub>Sample character A blinking once. The numbers are milliseconds since the start. 1 second = 1000 milliseconds.</sub>

Eyes close fast and open slowly: shut within 0.08 seconds, shut for 0.05, open again over 0.14. The next blink comes at a random moment 2 to 6 seconds later, and there is a 15% chance of a second blink right away. A fixed pause would start to look like a metronome.

### Never quite still

A real person cannot stand without moving at all. The app imitates that with a few **slowly wandering numbers**: each drifts smoothly between -1 and 1 and never repeats. The proper name for such a number is **Perlin noise**.

| Part of the body | Moves at most |
| --- | --- |
| Weight (hips from side to side) | 1.6 centimetres |
| Head turning left and right | 5 degrees |
| Head nodding, head tilting | 2.5 degrees, 2 degrees |
| Upper arms, elbows | 2 degrees, 3 degrees |

Every part has a number of its own, and each drifts at its own pace, so the parts never move together.

<img src="../assets/standing.en.png" alt="Two moments of sample character A standing, and a picture with both silhouettes laid over each other: the blue and the orange silhouette do not match exactly" width="80%">

<sub>Two moments of sample character A standing, 21 seconds apart. The middle picture lays both silhouettes over each other: blue is the earlier one, orange the later one.</sub>

When her weight shifts, the hips move to one side, both legs lean along, and the feet turn back the other way. So the soles stay flat on the same spot.

### Stretching

The stretch is a **movement with a beginning and an end**, 6.4 seconds long. It is a [`Movement`](../../unity/Assets/Tsukumo/Characters/Movement.cs): a small piece of code that answers "where is every part at second t?"

<img src="../assets/timeline.en.svg" alt="A timetable with eleven rows: arms, shoulders, back, head, fingers, heels, eyes and others, each with the time between 0 and 6.4 seconds when it moves. Every row starts and ends at a different moment" width="100%">

The most important thing in this timetable: **no two parts start at the same moment, and no two stop at the same moment**. The arms go first, the shoulders follow, then the back, the head, the heels. On the way down it is staggered just the same. If everything moved and stopped together, she would look like a machine.

Three more details that make it look human:

- **Easing**: every part starts slowly, is fastest in the middle and stops slowly, instead of moving at one steady speed.
- **A small move the other way first**: before the arms go up, the body dips a little.
- **An echo after the stop**: when the arms are down, they do not freeze. They swing a little, less each time.

On tiptoe the heels lift by 22 degrees. At the same time the app moves the whole body a little up and forward, so that the toes stay where they are. Otherwise she would slide as if she stood on ice.

### Hair and skirts that swing

The sample characters are VRM models. Such a model says by itself which bones are loose, and the UniVRM package makes them swing.

Models without those settings use [`LooseBones`](../../unity/Assets/Tsukumo/Characters/LooseBones.cs). For every loose bone it does only three things:

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["Keep moving at the<br>speed of the last frame"] --> b["Get pulled back to where<br>the body holds it"]
    b --> c["Keep the same<br>length"]
```

The first step makes it late, the second brings it back in the end, and the third keeps hair from being stretched. Together, hair flies out when the body moves, and swings back.

### 60 pictures per second

In the first version the app drew only 30 pictures per second while the mouse was not on her, to save power. The pictures came evenly, but 30 is too few for slow, continuous movement: you can see the steps. Now it is always 60.

These numbers were measured on my computer with sample character A, 6 seconds each:

| | Pictures per second | Time between two pictures (median) | Longest time between two | Share of one processor thread |
| --- | :-: | :-: | :-: | :-: |
| Before: limit 30 | 30.0 | 33.3 ms | 33.6 ms | 16% |
| Now: limit 60, standing | 60.0 | 16.7 ms | 32.9 ms | 28% |
| Now: limit 60, stretching | 60.0 | 16.7 ms | 17.5 ms | 33% |

The processor of my computer has 22 **threads**, which you can think of as 22 desks where work gets done at the same time. The app uses 28% of one of them, about 1.3% of the whole computer. The 32.9 ms in the second row was the slowest picture in those 6 seconds.

## 🔌 Adding a movement of your own

A new movement takes two steps. This "nod" example was tried in the real app.

**1. Write a `Movement`**: say how long it is, and which bones turn by how much at second `time`.

```csharp
using Tsukumo.Characters;
using UnityEngine;

public sealed class NodMovement : Movement
{
    public override float Seconds => 1.2f;

    public override void Pose(CharacterBones bones, float time)
    {
        float down = Bump(time, 0f, 0.4f, 1.2f);   // from 0 up to 1 and back to 0
        bones.Turn(HumanBodyBones.Neck, 6f * down, 0f, 0f);
        bones.Turn(HumanBodyBones.Head, 10f * down, 0f, 0f);
    }
}
```

**2. Hand it to the character** under a name:

```csharp
character.AddMovement("nod", new NodMovement());
character.Play("nod");
```

Here `character` is the `Character` component on the model. `FindObjectOfType<Character>()` finds it. Once added, the movement also shows up in the [right-click menu](right-click-menu.md) by itself.

What `CharacterBones` offers:

| You write | It means |
| --- | --- |
| `Turn(bone, x, y, z)` | Turn one bone by this many degrees more |
| `TurnBoth(left bone, x, y, z)` | The same on both sides, mirrored |
| `Arm(left or right, raise, close, twist, elbow)` | Place one arm, counted from hanging down |
| `Fingers(curl)` | 1 is a relaxed hand, 0 a flat one, 4 nearly a fist |
| `Tiptoe(degrees)` | Lift the heels, the toes stay in place |
| `Shift(metres)` | Move her weight to her right, the feet stay in place |

## ⚠️ Limits

- Movements are written as code. Complicated ones such as walking or dancing would be hard to write this way. They need recorded animations, which are not built.
- Only one movement with a beginning and an end can play at a time. While she is busy, `Play` answers "no".
- The knees do not bend when her weight shifts. The legs lean while staying straight. The shift is small, so it does not show.
- `LooseBones` does not know where the body is. In very large movements hair can pass through the body.
- The frame rate is fixed at 60. It does not follow the screen's refresh rate.

## 📂 Where the code is

| File | Part | What it does |
| --- | --- | --- |
| [`Character.cs`](../../unity/Assets/Tsukumo/Characters/Character.cs) | `Update` | The "every frame" diagram above |
| | `Breathe`, `Blink`, `Fidget` | Breathing, blinking, the small restless movements |
| | `Play`, `AddMovement` | Start a movement, add a new one |
| [`CharacterBones.cs`](../../unity/Assets/Tsukumo/Characters/CharacterBones.cs) | `Turn`, `Arm`, `Fingers`, `Tiptoe`, `Shift` | Turn bones in one way for every model |
| | `Apply` | Writes the result to the model and keeps the feet in place |
| [`Movement.cs`](../../unity/Assets/Tsukumo/Characters/Movement.cs) | `Movement` | What all movements have in common |
| | `StretchMovement` | The stretch |
| [`LooseBones.cs`](../../unity/Assets/Tsukumo/Characters/LooseBones.cs) | `Update` | Hair and skirts that swing |
| [`CharacterLoader.cs`](../../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | `BringToLife` | Gives a freshly loaded model all of this |
| [`DesktopCompanion.cs`](../../unity/Assets/Tsukumo/Desktop/DesktopCompanion.cs) | `frameRate` | How many pictures per second |
