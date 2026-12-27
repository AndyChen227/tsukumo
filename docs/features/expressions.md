<p align="right"><a href="expressions.zh.md"><img src="../assets/lang-en.svg" alt="English · 切换到中文" height="34"></a></p>

<sub>[🏠 Home](../../README.md) › [📘 Docs](../README.md) › [⚙️ Features](README.md) › 😊 Expressions</sub>

# 😊 Expressions

## 👀 What it does

She can change her expression. An expression is more than a face: **her face, a movement at the moment it changes, and the way she stands afterwards** all change together. The rest of the app only has to say a **name**:

```csharp
character.Show("happy");        // happy until the next change
character.Show("surprised", 3); // surprised for 3 seconds, then calm again by herself
```

<img src="../assets/expressions.en.png" alt="Seven full-body pictures of sample character A: neutral, both fists on her hips; happy, both fists raised; angry, stamping her right foot with her fists on her hips; sad, head and arms hanging; surprised, one hand over her mouth; relaxed, hands behind her back; wink, two fingers held up beside her face and the other fist on her hip" width="100%">

<sub>The seven expressions of sample character A, saved from the running app.</sub>

| Name in the code | Face | At the moment it changes | How she stands afterwards |
| --- | --- | --- | --- |
| `neutral` | Calm, her ordinary face | | Both fists on her hips. This is how she stands most of the day |
| `happy` | Happy | Raises both fists and jumps twice | Arms loose at her sides, swaying lightly from side to side |
| `angry` | Angry | Stamps her right foot and turns her face away with a huff | Leans towards you with her fists on her hips, elbows pulled back and shoulders up. Every few seconds she taps a foot twice |
| `sad` | Sad | A long sigh | Head hanging, shoulders slumped forward, arms hanging down |
| `surprised` | Surprised | Starts back with both hands up | One hand over her mouth |
| `relaxed` | Relaxed | One deep breath | Hands behind her back, weight on one leg |
| `wink` | One eye closed | | Head tilted, two fingers held up beside the open eye, the other fist on her hip |

For now you switch them by hand in the [right-click menu](right-click-menu.md). Later, when she chats and speaks up by herself, she will change her face in the same way.

The change is not a hard cut: the old face fades out over 0.12 seconds, then the new one fades in over 0.12 seconds, and one way of standing hands over to the next within 0.6 seconds. She keeps [blinking and breathing](movements.md) whatever her expression is.

## 🧠 How it works

### One name, two kinds of faces

Different models make expressions in completely different ways. If every part of the app had to know "how does this model's face work", every new kind of model would mean changing all those parts.

So there is an agreement in between, which programmers call an **interface**: whatever kind of face it is, it must understand the same sentence, "show the expression with this name". How it does that is the face's own business.

<img src="../assets/faces.en.svg" alt="On the left the call Show(&quot;happy&quot;) with two arrows. Kind 1: the shape changes step by step from calm to a smile. Kind 2: the smiling square is picked from a row of drawn faces" width="100%">

**Kind 1: the shape changes.** The sample characters work like this. Besides the ordinary face, the model file stores a few "reshaped faces", for example one with the corners of the mouth up and one with the eyebrows down. The app can mix anywhere between 0% and 100%, so an expression can appear smoothly. These stored shapes are called **blend shapes**, and the VRM format groups them into named expressions. The code for this is [`VrmFace`](../../unity/Assets/Tsukumo/Characters/VrmFace.cs).

**Kind 2: another picture is picked.** My own character works like this. Her eyes and her mouth are small flat patches, and each shows one square of a large picture that looks like a sheet of face stickers. Every point of a patch remembers "which spot of the picture belongs to me". These numbers are called **texture coordinates**, or UV. Shift them all by one square, and the patch shows a different drawing. Eyes and mouth are separate patches, so they can be combined freely. To blink, this kind of face shows the "half shut" and the "shut" square one after the other.

To the rest of the app the two kinds look exactly the same.

### The two things every face must do

The interface itself is short. This is all of it:

```csharp
public interface IFace
{
    // The names this face can show. "neutral" is always possible and not listed.
    IReadOnlyList<string> Names { get; }

    // Called every frame. amount: 0 is neutral, 1 is the full expression.
    // eyesClosed: 0 is open, 1 is shut; this is how blinking arrives.
    void Apply(string name, float amount, float eyesClosed);
}
```

### Fade out, then fade in

```mermaid
%%{init: {"flowchart": {"wrappingWidth": 400}}}%%
flowchart TD
    a["Old expression<br>100%"] -- "0.12 s" --> b["Neutral<br>0%"]
    b -- "0.12 s" --> c["New expression<br>100%"]
```

[`Character`](../../unity/Assets/Tsukumo/Characters/Character.cs) remembers only two things: which expression is shown, and how many percent of it. When someone asks for another one, it brings the percentage down to 0, swaps the name, and brings it back up to 100%.

A picture cannot be shown "by half", so the second kind of face simply swaps squares at the halfway point.

### The body is part of the expression

When only the face changed, she looked as if she wore a mask: an angry face on a body that stood there as if nothing had happened. A real person's mood shows in the whole body. So every expression has two things for the body:

| | What it is | How long | Its name in code |
| --- | --- | --- | --- |
| The movement at that moment | Done once when the expression appears, such as stamping a foot | 1.5 to 2.6 seconds | `Movement`, the same thing as on the [Movements](movements.md) page |
| The way of standing afterwards | Kept for as long as the expression lasts, such as a hanging head | As long as the expression | `Posture` |

<img src="../assets/angry.png" alt="Five moments of sample character A turning angry, seen from an angle: standing upright with her fists on her hips; right foot lifted; the foot stamps down and she bends forward; the face turned away; leaning forward with her elbows pulled back" width="80%">

<sub>Sample character A going from neutral to angry, seen from an angle. The numbers are seconds since the start. Her fists never leave her hips. What changes is everything around them: the stamp, the lean forward, the elbows going back.</sub>

<img src="../assets/surprised.png" alt="Five moments of sample character A turning surprised: mouth open; both hands thrown up beside the face; hands coming down; the right hand going to the mouth; the right hand over the mouth" width="80%">

<sub>Sample character A going from neutral to surprised. First the fright, and only when that is over does the hand go to her mouth.</sub>

`neutral` has a posture too: [hands on her hips](movements.md#hands-on-her-hips). So "calm" is not the absence of a posture. It is one posture among the others, and it can be replaced like the others.

How these two are mixed with breathing, blinking and other movements is described under [How movements join](movements.md#how-movements-join). Three postures (angry, sad, wink) are marked as "does not go with fidgeting". In those she does not start looking around or rocking on her toes by herself.

Which expression gets which body is all written in one file, [`Emotions.cs`](../../unity/Assets/Tsukumo/Characters/Emotions.cs). This half has nothing to do with how the face is made, so models with either kind of face use the same set.

### Expressions and blinking do not fight

Blinking is worked out on the [movement](movements.md) side and handed to the face as "how far the eyes are shut". Some expressions close the eyes already. The sample characters' happy face, for example, smiles with the eyes squeezed shut. A blink on top would push the eyelids too far, so `VrmFace` weakens the blink for those expressions.

### Where the names come from

UniVRM reads the expression names that a VRM model brings along. Older VRM files use another set of names, such as `joy` and `sorrow`. UniVRM turns them into the newer ones, `happy` and `sad`.

A model may also bring expressions beyond the seven above. The app lists them as they are, and they appear in the right-click menu too, without any change to the code.

## 🔌 Supporting another kind of face

If your model does it in a third way, write one new class that does the two things above. This is an outline, not a finished program:

```csharp
using System.Collections.Generic;
using Tsukumo.Characters;

public sealed class MyFace : IFace
{
    public IReadOnlyList<string> Names { get; } = new[] { Expressions.Happy, Expressions.Sad };

    public void Apply(string name, float amount, float eyesClosed)
    {
        // Change the model here: show this much (amount) of the expression
        // called name, and shut the eyes this far (eyesClosed).
    }
}
```

Then, where the model is loaded, hand it to the character together with the bones:

```csharp
model.AddComponent<Character>().Set(bones, new MyFace());
```

Everything else, the fading, the blinking, the body movements and the right-click menu, uses the new face right away.

## 🔌 Giving an expression a body

To replace the body movement of an expression, or to give a body to an expression beyond the seven that a model brings along, use `Embody`. The example below was tried in the real app. It replaces "happy" with a smug version: first a shrug, then standing with one fist on the hip.

**1. Write a `Posture`** that says how she stands while the expression lasts:

```csharp
using Tsukumo.Characters;
using UnityEngine;

public sealed class ProudPosture : Posture
{
    public override void Pose(CharacterBones bones, float time)
    {
        Poses.HandOnHip(bones, true, 1f);                 // left fist on the hip
        bones.Turn(HumanBodyBones.Chest, -4f, 0f, 0f);    // chest out
        bones.Turn(HumanBodyBones.Head, -5f, 0f, 0f);     // chin up
    }
}
```

**2. Tell the character** which movement and which posture belong to the expression. `ShrugMovement` is the example from the [Movements](movements.md#-adding-a-movement-of-your-own) page:

```csharp
character.Embody("happy", new ShrugMovement(), new ProudPosture());
```

Either of the two may be left out by writing `null`. In a posture, `time` counts the seconds since the posture began, which is enough for small changes such as "tap a foot every few seconds". If the posture does not go with fidgeting, add the line `public override bool Restless => false;`.

The way she stands most of the day is the posture of `neutral`, and it is changed in the same way. Both lines below were tried in the real app too:

```csharp
character.Embody("neutral", null, new ProudPosture());   // one fist on the hip from now on
character.Embody("neutral", null, null);                 // no posture: her arms hang
```

## ⚠️ Limits

- Only one expression at a time. "Angry" and "surprised" cannot be mixed.
- The body movements belong to the seven agreed names. For any other expression a model brings along, only the face changes, unless `Embody` gives it a body.
- The wink and `neutral` have no movement for the moment they begin, only a posture.
- The mouth does not move for speech yet, because she cannot speak yet.
- Not every model has every expression. When asked for one it lacks, `Show` answers "no" and the face stays as it is.
- The sample characters' wink uses the model's "left eye shut" shape.
- The code for the second kind of face is not in the repository, because it was written for my one private model. What is public is the interface and the first kind.

## 📂 Where the code is

| File | Part | What it does |
| --- | --- | --- |
| [`IFace.cs`](../../unity/Assets/Tsukumo/Characters/IFace.cs) | `IFace` | The two things every face must do |
| | `Expressions` | The seven agreed names |
| [`VrmFace.cs`](../../unity/Assets/Tsukumo/Characters/VrmFace.cs) | `VrmFace` | Faces of VRM models |
| [`Character.cs`](../../unity/Assets/Tsukumo/Characters/Character.cs) | `Show` | Changes the expression: face, movement and posture together |
| | `Embody` | Gives an expression a movement and a posture |
| | `UpdateFace` | Fades the face out and in |
| | `StandAs` | Mixes a posture into the pose by its weight |
| | `ExpressionNames` | The expressions this character has |
| [`Emotions.cs`](../../unity/Assets/Tsukumo/Characters/Emotions.cs) | `Emotions.AddTo` | Which body each of the seven agreed expressions gets |
| | `HandsOnHipsPosture` to `WinkPosture` | Those movements and postures themselves |
| [`Movement.cs`](../../unity/Assets/Tsukumo/Characters/Movement.cs) | `Posture` | What all postures have in common |
| [`CharacterLoader.cs`](../../unity/Assets/Tsukumo/Characters/CharacterLoader.cs) | `BringToLife` | Gives a loaded model its kind of face |
